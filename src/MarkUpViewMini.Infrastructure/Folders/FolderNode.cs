namespace MarkUpViewMini.Infrastructure.Folders;

/// <summary>
/// One entry of a single-level directory listing. A child directory is returned
/// without its own children; <see cref="CanExpand"/> says whether it may be listed later.
/// </summary>
public sealed record FolderNode(
    string Name,
    string FullPath,
    bool IsDirectory,
    IReadOnlyList<FolderNode> Children,
    string? Error,
    bool CanExpand = false);
