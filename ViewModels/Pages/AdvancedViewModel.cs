using System.Collections.ObjectModel;
using System.Diagnostics;
using BookDB.Models;
using BookDB.ViewModels.Components;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BookDB.ViewModels.Pages;

public partial class AdvancedViewModel : ViewModelBase
{
  [ObservableProperty]
  [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
  private string? booksFilePath;

  [ObservableProperty]
  [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
  private string? authorsFilePath;

  [ObservableProperty]
  [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
  private string? bookAuthorsFilePath;

  private bool CanImport()
  {
    return
      !string.IsNullOrWhiteSpace(BooksFilePath) &&
      !string.IsNullOrWhiteSpace(AuthorsFilePath) &&
      !string.IsNullOrWhiteSpace(BookAuthorsFilePath);
  }

  [RelayCommand(CanExecute = nameof(CanImport))]
  private void Import()
  {
    // Validate and import the selected files.
  }
}