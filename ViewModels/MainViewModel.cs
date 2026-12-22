using CommunityToolkit.Mvvm.Input;
using BookDB.ViewModels.Pages;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BookDB.ViewModels;

public partial class MainViewModel : ViewModelBase
{
  [ObservableProperty] public partial object? CurrentContent { get; set; }

  [RelayCommand]
  public void ShowBooks()
  {
    CurrentContent = new BooksViewModel();
  }

  [RelayCommand]
  public void ShowAuthors()
  {
    CurrentContent = new AuthorsViewModel();
  }

  [RelayCommand]
  public void ShowSeries()
  {
    CurrentContent = new SeriesViewModel();
  }

  [RelayCommand]
  public void ShowGenres()
  {
    CurrentContent = new GenresViewModel();
  }

  [RelayCommand]
  public void ShowAdvanced()
  {
    CurrentContent = new AdvancedViewModel();
  }
}
