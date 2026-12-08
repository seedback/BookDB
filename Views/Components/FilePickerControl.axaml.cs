using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace BookDB.Views.Components;

public partial class FilePickerControl : UserControl
{
  [GeneratedStyledProperty(DefaultValue = "All files")]
  public partial string FileType { get; set; }

  [GeneratedStyledProperty(DefaultValue = "*")]
  public partial string FileExtension { get; set; }

  [GeneratedStyledProperty(DefaultBindingMode = BindingMode.TwoWay)]
  public partial string? FilePath { get; set; }

  [GeneratedStyledProperty(DefaultValue = "Select file")]
  public partial string PickerTitle { get; set; }

  public FilePickerControl()
  {
    InitializeComponent();
  }

  private async void OnBrowseClick(
      object? sender,
      RoutedEventArgs e)
  {
    var topLevel = TopLevel.GetTopLevel(this);

    if (topLevel is null || !topLevel.StorageProvider.CanOpen)
      return;

    var files = await topLevel.StorageProvider.OpenFilePickerAsync(
        new FilePickerOpenOptions
        {
            Title = PickerTitle,
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType(FileType)
                {
                    Patterns = [FileExtension]
                }
            ]
        }
    );

    if (files.Count > 0 &&
        files[0].TryGetLocalPath() is string path)
    {
      SetCurrentValue(FilePathProperty, path);
    }
  }

  private void OnClearClick(
      object? sender,
      RoutedEventArgs e)
  {
    SetCurrentValue(FilePathProperty, null);
  }
}