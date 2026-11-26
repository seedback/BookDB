using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BookDB.ViewModels.Components;

public partial class PagerControlViewModel : ViewModelBase
{
  [ObservableProperty]
  private long currentPage = 1;

  [ObservableProperty]
  private long totalPages = 10;

  

  [RelayCommand]
  private void PreviousPage()
  {
    Debug.Print("previous page");
    ChangePage(--CurrentPage);
  }

  [RelayCommand]
  private void NextPage()
  {
    Debug.Print("next page");
    ChangePage(++CurrentPage);
  }

  private void ChangePage(long new_page)
  {
    // Clamp to valid range
    if (new_page < 1)
      CurrentPage = 1;
    else if (new_page > TotalPages)
      CurrentPage = TotalPages;
    else 
      CurrentPage = new_page;
  }
}
