using System;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BookDB.ViewModels.Components;

public partial class PagerControlViewModel : ViewModelBase
{
  public event EventHandler? PagerUpdated;

  [ObservableProperty] public partial long CurrentPage { get; set; } = 1;
  [ObservableProperty] public partial long PageOffset { get; set; } = 0;
  [ObservableProperty] public partial long TotalPages { get; set; } = 1;

  public long ElementsPerPage
  {
    get;
    set => SetElementsPerPage(ref field, value);
  } = 0;

  public long TotalElements
  {
    get;
    set => SetTotalElements(ref field, value);
  } = 0;

  [RelayCommand]
  private void PreviousPage()
  {
    Debug.Print("previous page");
    // ChangePage(--CurrentPage);
    ChangePageOffset(-ElementsPerPage);
  }

  [RelayCommand]
  private void NextPage()
  {
    Debug.Print("next page");
    // ChangePage(++CurrentPage);
    ChangePageOffset(ElementsPerPage);
  }

  private void ChangePageOffset(long offset)
  {
    PageOffset += offset;
    if (PageOffset < 0) PageOffset = 0;
    if (PageOffset > TotalElements) PageOffset -= offset;

    CalculateTotalPages();
    CalculateCurrentPage();
    PagerUpdated?.Invoke(this, EventArgs.Empty);
  }

  private void CalculateTotalPages()
  {
    TotalPages = (long)Math.Ceiling((double)TotalElements / ElementsPerPage);
  }

  private void CalculateCurrentPage()
  {
    CurrentPage =
        ((long)Math.Ceiling((double)PageOffset / ElementsPerPage)) + 1;
  }

  private void SetElementsPerPage(ref long field, long value)
  {
    SetProperty(ref field, value);
    CalculateTotalPages();
  }

  private void SetTotalElements(ref long field, long value)
  {
    SetProperty(ref field, value);
    CalculateTotalPages();
  }
}
