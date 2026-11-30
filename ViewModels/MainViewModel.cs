using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BookDB.Services;
using BookDB.ViewModels.Pages;

namespace BookDB.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private object? _currentContent;

    public object? CurrentContent
    {
        get => _currentContent;
        set => SetProperty(ref _currentContent, value);
    }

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
