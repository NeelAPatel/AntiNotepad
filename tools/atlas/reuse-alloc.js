export function allocate(chats, { gapHours }) {
 const byId = new Map(chats.map(c => [c.id, c]));
 const spans = new Map(chats.map(c => { const times = [...c.times].sort((a,b) => a-b); const start = byId.has(c.parent) && Number.isFinite(c.spawn) ? c.spawn : times[0]; return [c.id, {start, end: times.at(-1), times: [...new Set([start, ...times])].sort((a,b) => a-b)}]; }));
 const rows = [], rowOf = new Map(), handoffs = [], g = gapHours * 3600000;
 const ordered = [...chats].sort((a,b) => spans.get(a.id).start-spans.get(b.id).start || String(a.id).localeCompare(String(b.id)));
 for (const chat of ordered) {
  const span = spans.get(chat.id), parentRow = rowOf.get(chat.parent), choices = [];
  if (gapHours !== null && (!byId.has(chat.parent) || parentRow !== undefined)) for (const row of rows) for (const hostId of row.items) {
   const host = byId.get(hostId), hs = spans.get(hostId);
   for (let j=0;j<hs.times.length;j++) {
    const prevEnd=hs.times[j], nextTime=hs.times[j+1];
    if (nextTime === undefined && !host.concluded && !host.ended) continue;
    const start=prevEnd+g, end=nextTime === undefined ? Infinity : nextTime-g;
    if (span.start<start || span.end>end || (parentRow !== undefined && row.index<=parentRow)) continue;
    const conflict=row.items.some(id => { if(id===hostId) return false; const s=spans.get(id); return span.start < s.end+g && span.end+g > s.start; });
    if (!conflict) choices.push({row, hostId, prevEnd, start, end});
   }
  }
  choices.sort((a,b) => parentRow !== undefined ? ((a.row.index>parentRow?0:1)-(b.row.index>parentRow?0:1) || Math.abs(a.row.index-parentRow)-Math.abs(b.row.index-parentRow) || a.row.index-b.row.index || b.prevEnd-a.prevEnd) : a.row.index-b.row.index || b.prevEnd-a.prevEnd);
  let choice=choices[0], row=choice?.row;
  if (!row) { let at=rows.length; if(parentRow!==undefined){at=parentRow+1; const descendant=id=>{let p=byId.get(id)?.parent,seen=new Set();while(p && !seen.has(p)){if(p===chat.parent)return true;seen.add(p);p=byId.get(p)?.parent}return false}; for(const r of rows)if(r.index>parentRow && r.items.some(descendant))at=Math.max(at,r.index+1)} row={index:at,items:[]}; rows.splice(at,0,row); rows.forEach((r,index)=>{r.index=index;for(const id of r.items)rowOf.set(id,index)}); for(const h of handoffs)if(h.row>=at)h.row++; }
  else handoffs.push({row:row.index,prev:choice.hostId,next:chat.id,prevEnd:choice.prevEnd,nextStart:span.start,waitHours:(span.start-choice.prevEnd)/3600000,windowStart:choice.start,windowEnd:choice.end});
  row.items.push(chat.id); rowOf.set(chat.id,row.index);
 }
 return {rows,rowOf,handoffs,spans};
}
export function checkInvariants(result, chats, gapHours) {
 const byId=new Map(chats.map(c=>[c.id,c])), g=(gapHours ?? 0)*3600000; let overlaps=0, outsideWindow=0, minWaitHours=Infinity;
 for (const row of result.rows) {
  const intervals=[];
  for(const id of row.items) { const s=result.spans.get(id), guests=result.handoffs.filter(h=>h.row===row.index && h.prev===id).map(h=>result.spans.get(h.next)).sort((a,b)=>a.start-b.start); let start=s.start; for(const guest of guests){if(guest.start>=start && guest.end<=s.end){intervals.push({id,start,end:guest.start-g}); start=guest.end+g;}} intervals.push({id,start,end:s.end}); }
  intervals.sort((a,b)=>a.start-b.start || a.end-b.end);
  for(let i=0;i<intervals.length;i++) for(let j=i+1;j<intervals.length;j++){const a=intervals[i],b=intervals[j];if(a.id===b.id)continue;if(b.start<=a.end)overlaps++; else minWaitHours=Math.min(minWaitHours,(b.start-a.end)/3600000);}
 }
 for(const h of result.handoffs){const s=result.spans.get(h.next),host=byId.get(h.prev), hs=result.spans.get(h.prev), idx=hs.times.indexOf(h.prevEnd), next=hs.times[idx+1]; if(!host || s.start<h.prevEnd+g || (next!==undefined && s.end>next-g) || (next===undefined && !host.concluded && !host.ended)) outsideWindow++; minWaitHours=Math.min(minWaitHours,h.waitHours); if(next!==undefined)minWaitHours=Math.min(minWaitHours,(next-s.end)/3600000);}
 return {overlaps,minWaitHours,outsideWindow,ok:overlaps===0 && outsideWindow===0 && minWaitHours>=g/3600000};
}
