using System.Collections.ObjectModel;
using System.Diagnostics;
using BookDB.Models;
using BookDB.ViewModels.Components;

namespace BookDB.ViewModels.Pages;

public partial class SeriesViewModel : ViewModelBase
{
  public PagerControlViewModel Pager { get; } = new() { TotalPages = 1 };

  public ObservableCollection<SeriesRecord> Series { get; set; } =
  [
      new(1, "Rowling, J. K.", ""),
      new(2, "Person, Some", ""),
      new(3, "Tolkien, J. R. R.", "")
  ];

  public SeriesViewModel()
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
