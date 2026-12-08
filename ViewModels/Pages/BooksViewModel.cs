using System.Collections.ObjectModel;
using System.Diagnostics;
using BookDB.Models;
using BookDB.ViewModels.Components;

namespace BookDB.ViewModels.Pages;

public partial class BooksViewModel : ViewModelBase
{
  public PagerControlViewModel Pager { get; } = new() { TotalPages = 1 };

  public ObservableCollection<BookRecord> Books { get; set; } =
  [
      new(1, "Harry Potter", "", "", "", 1998, 1999),
      new(2, "Mockingjay", "", "", "", 1998, 1999),
      new(3, "Lord of The Rings", "", "", "", 1998, 1999)
  ];

  public BooksViewModel()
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
