using System.Collections.ObjectModel;
using MarkUpViewMini.Infrastructure.Folders;

namespace MarkUpViewMini.App.ViewModels;

/// <summary>
/// A sidebar tree entry whose children are read only when the directory is expanded.
/// An unread directory holds one placeholder child so the tree still shows its expander.
/// </summary>
public sealed class FolderTreeItemViewModel : ObservableObject
{
    private const string PlaceholderName = "…";

    private string? error;
    private LoadState state;

    private FolderTreeItemViewModel(
        string name,
        string fullPath,
        bool isDirectory,
        bool canExpand,
        bool isPlaceholder,
        string? error)
    {
        Name = name;
        FullPath = fullPath;
        IsDirectory = isDirectory;
        CanExpand = canExpand;
        IsPlaceholder = isPlaceholder;
        this.error = error;
    }

    public string Name { get; }

    public string FullPath { get; }

    public bool IsDirectory { get; }

    public bool CanExpand { get; }

    public bool IsPlaceholder { get; }

    public string? Error
    {
        get => error;
        private set => SetProperty(ref error, value);
    }

    public ObservableCollection<FolderTreeItemViewModel> Children { get; } = [];

    internal bool IsLoaded => state == LoadState.Loaded;

    /// <summary>Creates a node whose children come from an already-read listing.</summary>
    internal static FolderTreeItemViewModel FromListing(FolderNode listing)
    {
        ArgumentNullException.ThrowIfNull(listing);
        var item = FromEntry(listing);
        item.CompleteLoad(listing);
        return item;
    }

    private static FolderTreeItemViewModel FromEntry(FolderNode entry)
    {
        var item = new FolderTreeItemViewModel(
            entry.Name,
            entry.FullPath,
            entry.IsDirectory,
            entry.IsDirectory && entry.CanExpand && entry.Error is null,
            isPlaceholder: false,
            entry.Error);
        if (item.CanExpand)
        {
            item.Children.Add(CreatePlaceholder(entry.FullPath));
        }

        return item;
    }

    private static FolderTreeItemViewModel CreatePlaceholder(string parentPath) =>
        new(PlaceholderName, parentPath, isDirectory: false, canExpand: false, isPlaceholder: true, error: null);

    /// <summary>Marks the node as loading; false when it is already loaded, loading, or cannot expand.</summary>
    internal bool TryBeginLoad()
    {
        if (!CanExpand || state != LoadState.NotLoaded)
        {
            return false;
        }

        state = LoadState.Loading;
        return true;
    }

    /// <summary>Returns a node whose load was abandoned to the state where the next expand reads it again.</summary>
    internal void CancelLoad()
    {
        if (state == LoadState.Loading)
        {
            state = LoadState.NotLoaded;
        }
    }

    internal void CompleteLoad(FolderNode listing)
    {
        ArgumentNullException.ThrowIfNull(listing);
        state = LoadState.Loaded;
        Error = listing.Error;
        Children.Clear();
        foreach (var child in listing.Children)
        {
            Children.Add(FromEntry(child));
        }
    }

    private enum LoadState
    {
        NotLoaded,
        Loading,
        Loaded,
    }
}
