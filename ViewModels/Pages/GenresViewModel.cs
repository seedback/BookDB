using System.Collections.ObjectModel;
using System.Diagnostics;
using BookDB.Models;
using BookDB.ViewModels.Components;

namespace BookDB.ViewModels.Pages;

public partial class GenresViewModel : ViewModelBase
{
  public PagerControlViewModel Pager { get; } = new() { TotalPages = 1 };

  public ObservableCollection<GenreRecord> Genres { get; set; } =
  [
      new(1, "Fantasy", ""),
      new(2, "Sci-fi", ""),
      new(3, "Crime", "")
  ];

  public GenresViewModel()
  {
    Pager.PropertyChanged += (_, e) =>
    {
      if (e.PropertyName == nameof(PagerControlViewModel.CurrentPage))
      {
        Debug.Print("changed page to {0}", Pager.CurrentPage);
        // Add any logic needed when the page changes
        // (e.g., reload data for the new page)
      }
    };
  }
}
