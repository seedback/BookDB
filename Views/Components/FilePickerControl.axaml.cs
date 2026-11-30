using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace BookDB.Views.Components;

public partial class FilePickerControl : UserControl
{
  public static readonly StyledProperty<string?> FilePathProperty =
    AvaloniaProperty.Register<FilePickerControl, string?>(
      nameof(FilePath),
      defaultBindingMode: BindingMode.TwoWay
    );

  public string? FilePath
  {
    get => GetValue(FilePathProperty);
    set => SetValue(FilePathProperty, value);
  }

  public static readonly StyledProperty<string> PickerTitleProperty =
    AvaloniaProperty.Register<FilePickerControl, string>(
      nameof(PickerTitle),
      "Select file"
    );

  public string PickerTitle
  {
    get => GetValue(PickerTitleProperty);
    set => SetValue(PickerTitleProperty, value);
  }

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
        FileTypeFilter = new[]
        {
          new FilePickerFileType("CSV files")
          {
            Patterns = new[] { "*.csv" }
          }
        }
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