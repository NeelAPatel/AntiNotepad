#!/usr/bin/env bash
# Run or resume one headless Codex session, with a shared event log and usage ledger.
# Usage: .coord/tools/codex-run.sh <role> <task-id> <task-file> [extra codex args]
#        .coord/tools/codex-run.sh resume <role> <task-id> <task-file>
# Env:   CODEX_BUDGET_TAG  ledger tag (default: today). CODEX_EFFORT overrides the role's effort. CODEX_REVIEW_EFFORT (medium)
#        CODEX_TIMEOUT_MIN per-run wall limit (default 45). CODEX_WORKDIR (default: repo root). CODEX_DRY=1 prints the plan only.
#        CODEX_SANDBOX workspace-write (default) or read-only. CODEX_NETWORK=1 opts into network.
set -u
ROOT="$(cd "$(dirname "$0")/../.." && pwd -W)"
MODE=run
if [[ "${1:-}" == resume ]]; then MODE=resume; shift; fi
role="${1:?role: quick|worker|terra|director|backup|reviewer}"; task="${2:?task id, e.g. Loop24-loop-check-fixes}"; file="${3:?task file}"; shift 3
EXTRA=("$@")
BRIEF_SOURCE="$(cd "$(dirname "$file")" && pwd -W)/$(basename "$file")"
NETWORK_ARGS=()
if [[ "${CODEX_NETWORK:-0}" == 1 ]]; then NETWORK_ARGS=(-c sandbox_workspace_write.network_access=true); fi
SANDBOX="${CODEX_SANDBOX-workspace-write}"
case "$SANDBOX" in
  workspace-write|read-only) ;;
  *) echo "invalid CODEX_SANDBOX '$SANDBOX': expected workspace-write or read-only" >&2; exit 2;;
esac
if [[ ! "$task" =~ ^[A-Z][A-Za-z0-9]*(-[a-z0-9]+)+$ ]]; then
  echo "invalid task name '$task': expected <ID>-<slug> using ASCII letters, digits, and hyphens (slug lowercase)" >&2
  exit 2
fi
WORKDIR="${CODEX_WORKDIR:-$ROOT}"; TAG="${CODEX_BUDGET_TAG:-$(date +%F)}"; TMIN="${CODEX_TIMEOUT_MIN:-45}"
# Ledger and logs live in the main checkout, so they cover every worktree's runs and outlive worktree removal.
MAIN="$(cd "$(git -C "$ROOT" rev-parse --path-format=absolute --git-common-dir 2>/dev/null)/.." 2>/dev/null && pwd -W)" || MAIN="$ROOT"
[ -n "$MAIN" ] || MAIN="$ROOT"; LOGS="$MAIN/.coord/logs"
LEDGER="$LOGS/usage.tsv"; mkdir -p "$LOGS" "$ROOT/.coord/reports"; touch "$LEDGER"

# Record each run in the usage ledger; automatic launches never change models.
tier() { case "$1" in
  quick)    echo "gpt-6.1-terra ${CODEX_EFFORT:-low}";;
  worker)   echo "gpt-6.1-terra ${CODEX_EFFORT:-high}";;
  terra)    echo "gpt-6.1-terra ${CODEX_EFFORT:-medium}";;
  director) echo "gpt-6.1-terra ${CODEX_EFFORT:-medium}";;
  backup)   echo "gpt-5.6-luna ${CODEX_EFFORT:-medium}";;
  reviewer) echo "gpt-6.1-terra ${CODEX_REVIEW_EFFORT:-medium}";;
  *) return 1;; esac; }
tier "$role" >/dev/null || { echo "unknown role $role (expected quick|worker|terra|director|backup|reviewer)" >&2; exit 2; }

before_file=""; encoded_args=(); encoded='x'
if [[ "$MODE" == run && "${CODEX_DRY:-0}" != 1 ]]; then
  brief_copy="$(mktemp "${TMPDIR:-/tmp}/codex-brief.XXXXXXXX")" || exit 3
  before_file=""
  trap 'rm -f -- "$brief_copy" ${before_file:+"$before_file"}' EXIT
  cp -- "$file" "$brief_copy" || { echo "Launch refused: cannot copy brief." >&2; exit 3; }
  file="$brief_copy"
  encoded_args=(); encoded='x'
  for arg in "${EXTRA[@]}"; do
    encoded+=":$(printf '%s' "$arg" | base64 | tr -d '\r\n')"
  done
  if ((${#EXTRA[@]})); then encoded_args=(-EncodedArgs "$encoded"); fi
  CODEX_WORKDIR="$WORKDIR" pwsh -NoProfile -File "$ROOT/.coord/tools/codex-preview.ps1" check "$role" "$task" "$file" "${encoded_args[@]}" || {
    echo "Launch refused: show the preview, get the user's yes, then run ok for this brief." >&2; exit 3;
  }
  # Keep approved bytes intact for the fingerprint check; add progress instructions afterward.
  step_list="$(awk -F'|' '
    /^## Steps[[:space:]]*$/ { inside=1; next }
    /^## / { if (inside) exit }
    inside && $4 ~ /^[[:space:]]*[0-9]+[[:space:]]*$/ { gsub(/[[:space:]]/, "", $4); print $4 }
  ' "$file" | sort -nu | paste -sd, -)"
  [ -n "$step_list" ] || step_list=1
  printf '\n\n## Required progress markers\nFor each numbered step below, print [STEP n START] when you begin it and [STEP n DONE] only when it is complete. Put the markers in your progress message. Steps: %s. If the brief has no Steps table, treat step 1 as the whole brief.\n' "$step_list" >> "$file"
  before_file="$(mktemp "${TMPDIR:-/tmp}/codex-before.XXXXXXXX")" || exit 3
  git -C "$WORKDIR" status --porcelain=v1 -uall 2>/dev/null | while IFS= read -r status; do
    path="${status:3}"
    if [[ "$path" == *' -> '* ]]; then path="${path##* -> }"; fi
    path="${path#\"}"; path="${path%\"}"
    hash="$(git -C "$WORKDIR" hash-object -- "$path" 2>/dev/null || printf missing)"
    printf '%s\t%s\n' "$path" "$hash"
  done > "$before_file"
fi

json_escape() { printf '%s' "$1" | sed 's/\\/\\\\/g; s/"/\\"/g'; }
write_result() {
  local r="$1" rc="$2" result="$LOGS/$task.$1.result.md"
  local timeout_arg=()
  [ "$rc" -eq 124 ] && timeout_arg=(-Timeout)
  printf '%s\n' "--- run result: $task / $r ---"
  if [ -n "${before_file:-}" ]; then
    pwsh -NoProfile -File "$ROOT/.coord/tools/codex-feed.ps1" result "$task" "$r" -ExitCode "$rc" "${timeout_arg[@]}" -BeforeFile "$before_file" | tee "$result"
  else
    pwsh -NoProfile -File "$ROOT/.coord/tools/codex-feed.ps1" result "$task" "$r" -ExitCode "$rc" "${timeout_arg[@]}" | tee "$result"
  fi
}
finish_run() {
  local r="$1" rc="$2" log="$LOGS/$task.$1.log" ended
  ended="$(date -u +%FT%TZ)"
  printf '{"type":"codex_wrapper.exit","task":"%s","role":"%s","ended":"%s","exit_code":%s}\n' \
    "$(json_escape "$task")" "$(json_escape "$r")" "$ended" "$rc" >> "$log"
  write_result "$r" "$rc"
  if [[ "$SANDBOX" == read-only ]]; then
    printf '%s\n' 'Format: not checked (read-only run)' | tee -a "$LOGS/$task.$r.result.md"
  else
    local format_line
    format_line="$(pwsh -NoProfile -File "$ROOT/.coord/tools/codex-format.ps1" -Workdir "$WORKDIR" 2>&1)" || format_line="Format: not checked (format check failed: $format_line)"
    printf '%s\n' "$format_line" | tee -a "$LOGS/$task.$r.result.md"
  fi
}

if [[ "$MODE" == resume && "${CODEX_DRY:-0}" == 1 ]]; then
  echo "PLAN: resume role=$role task=$task brief=$file"
  exit 0
fi

if [[ "$MODE" == resume ]]; then
  plan_file="$(mktemp "${TMPDIR:-/tmp}/codex-resume.XXXXXXXX")" || exit 3
  trap 'rm -f -- "$plan_file"' EXIT
  resume_args=()
  ((${#EXTRA[@]})) && resume_args=(-ExtraArgsUsed)
  pwsh -NoProfile -File "$ROOT/.coord/tools/codex-feed.ps1" resume "$task" "$role" -BriefFile "$BRIEF_SOURCE" -OutputPlan "$plan_file" "${resume_args[@]}" || exit 3
  plan=(); mapfile -d '' -t plan < "$plan_file"
  if ((${#plan[@]} < 9)); then echo "Refused: incomplete resume plan." >&2; exit 3; fi
  model="${plan[0]}"; effort="${plan[1]}"; SANDBOX="${plan[2]}"; network="${plan[3]}"; thread_id="${plan[4]}"; WORKDIR="${plan[5]}"; out="${plan[6]}"; resume_prompt="${plan[7]}"; extra_count="${plan[8]}"
  if [[ "$extra_count" != 0 ]]; then echo "Refused: resume plan contains extra arguments." >&2; exit 3; fi
  NETWORK_ARGS=(); [[ "$network" == 1 ]] && NETWORK_ARGS=(-c sandbox_workspace_write.network_access=true)
  log="$LOGS/$task.$role.log"; start=$(date +%s); cd "$WORKDIR" || exit 3
  ANTINOTEPAD_CODEX=1 timeout "${TMIN}m" codex exec resume --json -m "$model" -c model_reasoning_effort="$effort" -c 'windows.sandbox="unelevated"' -c approval_policy="never" -c sandbox_mode="$SANDBOX" \
    "${NETWORK_ARGS[@]}" --output-last-message "$out" "$thread_id" - <<< "$resume_prompt" >> "$log" 2>&1
  rc=$?
  printf '%s\t%s\t%s\t%s\t%s\t%s\t%ss\t%s\n' "$TAG" "$(date +%FT%T)" "$role" "$model" "$task" "exit=$rc" "$(( $(date +%s) - start ))" "$effort" >> "$LEDGER"
  if [[ $rc -ne 0 ]]; then
    pwsh -NoProfile -File "$ROOT/.coord/tools/codex-feed.ps1" limit "$task" "$role" -ExitCode "$rc" -Workdir "$WORKDIR" -BriefFile "$BRIEF_SOURCE" -Model "$model" -Effort "$effort" -Sandbox "$SANDBOX" -Network "$network" -Resuming
    limit_rc=$?
    if [[ $limit_rc -eq 0 ]]; then write_result "$role" "$rc"; echo "Format: not checked (usage limit)" | tee -a "$LOGS/$task.$role.result.md"; exit "$rc"; fi
    if [[ $limit_rc -ne 1 ]]; then write_result "$role" "$rc"; echo "Format: not checked (limit handling failed)" | tee -a "$LOGS/$task.$role.result.md"; echo "LIMIT-ERROR: $log: limit handling failed; nothing will resume by itself." >&2; exit "$rc"; fi
    finish_run "$role" "$rc"; pwsh -NoProfile -File "$ROOT/.coord/tools/codex-feed.ps1" resume-failed "$task" "$role" -ExitCode "$rc"; echo "FAIL: $role exit=$rc. Record retained for manual resume (see log)." >&2; exit "$rc"
  fi
  finish_run "$role" 0; pwsh -NoProfile -File "$ROOT/.coord/tools/codex-feed.ps1" clear "$task" "$role"; echo "DONE via resume. Last message: $out  Log: $log"; exit 0
fi

if [[ "${CODEX_DRY:-0}" == 1 ]]; then
  read -r model effort <<<"$(tier "$role")"
  echo "PLAN: role=$role model=$model effort=$effort sandbox=$SANDBOX workdir=$WORKDIR task=$file timeout=${TMIN}m ${NETWORK_ARGS[*]}"
  exit 0
fi

r="$role"; log="$LOGS/$task.$r.log"; out="$LOGS/$task.$r.last.md"
read -r model effort <<<"$(tier "$r")"
echo "PLAN: role=$r model=$model effort=$effort sandbox=$SANDBOX workdir=$WORKDIR task=$file log=$log report=$out timeout=${TMIN}m ${NETWORK_ARGS[*]}"
pwsh -NoProfile -File "$ROOT/.coord/tools/codex-feed.ps1" retire "$task" "$r" || exit 3
start=$(date +%s); started="$(date -u +%FT%TZ)"
printf '{"type":"codex_wrapper.start","task":"%s","role":"%s","brief":"%s","workdir":"%s","started":"%s","run_id":"%s"}\n' \
  "$(json_escape "$task")" "$(json_escape "$r")" "$(json_escape "$BRIEF_SOURCE")" "$(json_escape "$WORKDIR")" "$started" "$$-$RANDOM" > "$log"
[ -n "${CODEX_TRACE:-}" ] && set -x
ANTINOTEPAD_CODEX=1 timeout "${TMIN}m" codex exec --json -m "$model" -c model_reasoning_effort="$effort" -c 'windows.sandbox="unelevated"' \
  "${NETWORK_ARGS[@]}" -C "$WORKDIR" --sandbox "$SANDBOX" --output-last-message "$out" "${EXTRA[@]}" - < "$file" >> "$log" 2>&1
rc=$?
printf '%s\t%s\t%s\t%s\t%s\t%s\t%ss\t%s\n' "$TAG" "$(date +%FT%T)" "$r" "$model" "$task" "exit=$rc" "$(( $(date +%s) - start ))" "$effort" >> "$LEDGER"
if [[ $rc -ne 0 ]]; then
  resume_args=(); [[ "$MODE" == resume ]] && resume_args=(-Resuming)
  pwsh -NoProfile -File "$ROOT/.coord/tools/codex-feed.ps1" limit "$task" "$r" -ExitCode "$rc" -BeforeFile "$before_file" -BriefFile "$BRIEF_SOURCE" -PromptBriefFile "$file" -Workdir "$WORKDIR" -EncodedArgs "$encoded" -Model "$model" -Effort "$effort" -Sandbox "$SANDBOX" -Network "${CODEX_NETWORK:-0}" "${resume_args[@]}"
  limit_rc=$?
  if [[ $limit_rc -eq 0 ]]; then write_result "$role" "$rc"; echo "Format: not checked (usage limit)" | tee -a "$LOGS/$task.$role.result.md"; exit "$rc"; fi
  if [[ $limit_rc -ne 1 ]]; then write_result "$role" "$rc"; echo "Format: not checked (limit handling failed)" | tee -a "$LOGS/$task.$role.result.md"; echo "LIMIT-ERROR: $log: limit handling failed; nothing will resume by itself." >&2; exit "$rc"; fi
  finish_run "$r" "$rc"; echo "FAIL: $r exit=$rc. Not retrying (see log)." >&2; exit "$rc"
fi
finish_run "$r" 0; pwsh -NoProfile -File "$ROOT/.coord/tools/codex-feed.ps1" clear "$task" "$r"; echo "DONE via $r. Last message: $out  Log: $log"; exit 0
