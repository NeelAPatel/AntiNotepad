// Protects Production storage from Developer notes locations.
using System.Text.Json;

namespace AntiNotepad.Platform;

/// <summary>Validates Developer paths against supplied Production roots.</summary>
internal sealed class ProductionGuard(string productionHome, string documents)
{
    internal static ProductionGuard ForCurrentUser() => new(
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppInfo.DataFolderName),
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));

    /// <summary>Runs startup only after a Developer location passes validation.</summary>
    internal static int Start(bool developer, string? data, Func<string?> validate, Action<string> refuse, Func<int> proceed)
    {
        var error = developer ? (string.IsNullOrWhiteSpace(data)
            ? "This is a development build. Start it with tools/dev.ps1."
            : validate()) : null;
        if (error is null) return proceed();
        refuse(error);
        return 1;
    }

    /// <summary>Checks the data home and its saved target before startup effects.</summary>
    internal string? CheckStartup(string? data)
    {
        if (string.IsNullOrWhiteSpace(data)) return "This is a development build. Start it with tools/dev.ps1.";
        try
        {
            var roots = ProtectedRoots();
            CheckPath(data, roots);
            Scan(data);
            var target = ReadPointer(data);
            if (target is not null)
            {
                CheckPath(target, roots);
                Scan(target);
            }
            return null;
        }
        catch (Exception ex) { return $"The development notes folder cannot be used: {ex.Message}"; }
    }

    /// <summary>Checks both sides of a notes-folder change before inspecting or moving them.</summary>
    internal string? CheckChange(string source, string target)
    {
        try
        {
            var roots = ProtectedRoots();
            CheckPath(source, roots);
            CheckPath(target, roots);
            Scan(source);
            Scan(target);
            return null;
        }
        catch (Exception ex) { return $"The development notes folder cannot be used: {ex.Message}"; }
    }

    private string[] ProtectedRoots()
    {
        if (string.IsNullOrWhiteSpace(productionHome) || string.IsNullOrWhiteSpace(documents))
            throw new IOException("Windows did not provide Production folder paths.");
        var home = Resolve(productionHome);
        var defaultNotes = Resolve(Path.Combine(documents, AppInfo.DataFolderName));
        var pointer = ReadPointer(productionHome);
        return pointer is null ? [home, defaultNotes] : [home, defaultNotes, Resolve(pointer)];
    }

    private static string? ReadPointer(string home)
    {
        string json;
        try { json = File.ReadAllText(Path.Combine(home, NotesLocation.PointerFileName)); }
        catch (FileNotFoundException) { return null; }
        catch (DirectoryNotFoundException) { return null; }
        using var document = JsonDocument.Parse(json);
        if (!document.RootElement.TryGetProperty("NotesFolder", out var property) || property.ValueKind != JsonValueKind.String
            || property.GetString() is not { } value || string.IsNullOrWhiteSpace(value) || !Path.IsPathFullyQualified(value))
            throw new IOException($"The notes pointer in {home} is invalid.");
        return value;
    }

    private static void CheckPath(string path, string[] roots)
    {
        var resolved = Resolve(path);
        if (roots.Any(root => Overlaps(root, resolved)))
            throw new IOException($"{path} overlaps a Production folder.");
    }

    private static bool Overlaps(string left, string right) => Contains(left, right) || Contains(right, left);

    private static bool Contains(string parent, string child)
    {
        var relative = Path.GetRelativePath(parent, child);
        return !Path.IsPathRooted(relative) && relative != ".." && !relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal);
    }

    private static string Resolve(string path, int depth = 0)
    {
        if (depth > 32) throw new IOException($"Too many links while resolving {path}.");
        var full = Path.GetFullPath(path);
        var root = Path.GetPathRoot(full) ?? throw new IOException($"Cannot resolve {path}.");
        var current = root;
        var missing = false;
        var parts = full[root.Length..].Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries);
        for (var i = 0; i < parts.Length; i++)
        {
            current = Path.Combine(current, parts[i]);
            if (missing) continue;
            FileAttributes attributes;
            try { attributes = File.GetAttributes(current); }
            catch (FileNotFoundException) { missing = true; continue; }
            catch (DirectoryNotFoundException) { missing = true; continue; }
            if (i < parts.Length - 1 && (attributes & FileAttributes.Directory) == 0)
                throw new IOException($"A path ancestor is not a folder: {current}");
            if ((attributes & FileAttributes.ReparsePoint) == 0) continue;
            FileSystemInfo info = (attributes & FileAttributes.Directory) != 0 ? new DirectoryInfo(current) : new FileInfo(current);
            if (info.LinkTarget is null) continue;
            var target = info.ResolveLinkTarget(true)?.FullName ?? throw new IOException($"Cannot resolve link {current}.");
            current = Resolve(target, depth + 1);
        }
        return Path.TrimEndingDirectorySeparator(Path.GetFullPath(current));
    }

    private static void Scan(string path)
    {
        var full = Path.GetFullPath(path);
        FileAttributes attributes;
        try { attributes = File.GetAttributes(full); }
        catch (FileNotFoundException) { return; }
        catch (DirectoryNotFoundException) { return; }
        FileSystemInfo info = (attributes & FileAttributes.Directory) != 0 ? new DirectoryInfo(full) : new FileInfo(full);
        if (info.LinkTarget is not null) throw new IOException($"Links are not allowed in development folders: {full}");
        if ((attributes & FileAttributes.Directory) == 0) throw new IOException($"Not a folder: {full}");
        foreach (var entry in Directory.EnumerateFileSystemEntries(full))
        {
            attributes = File.GetAttributes(entry);
            info = (attributes & FileAttributes.Directory) != 0 ? new DirectoryInfo(entry) : new FileInfo(entry);
            if (info.LinkTarget is not null) throw new IOException($"Links are not allowed in development folders: {entry}");
            if ((attributes & FileAttributes.Directory) != 0) Scan(entry);
        }
    }
}
