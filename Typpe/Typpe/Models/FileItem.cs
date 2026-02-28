namespace Typpe.Models;

public sealed record FileItem(
        string Name,
        string FullPath,
        string Icon,
        string Shortcut,
        bool IsFolder
    );