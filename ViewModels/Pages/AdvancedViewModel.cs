using System.Diagnostics;
using BookDB.Database.Importing;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BookDB.ViewModels.Pages;

public partial class AdvancedViewModel : ViewModelBase
{
  [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
  private string? booksFilePath;

  [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
  private string? authorsFilePath;

  [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
  private string? bookAuthorsFilePath;

  private bool CanImport()
  {
    return
        !(string.IsNullOrWhiteSpace(BooksFilePath) &&
          string.IsNullOrWhiteSpace(AuthorsFilePath) &&
          string.IsNullOrWhiteSpace(BookAuthorsFilePath));
  }

  [RelayCommand(CanExecute = nameof(CanImport))]
  private void Import()
  {
    Debug.Print("Books filepath: {0}", BooksFilePath);
    Debug.Print("Authors filepath: {0}", AuthorsFilePath);
    Debug.Print("BookAuthors filepath: {0}", BookAuthorsFilePath);

    AccessDbImporter.ImportDb(BooksFilePath,
        AuthorsFilePath,
        BookAuthorsFilePath);
  }
}