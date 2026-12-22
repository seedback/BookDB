using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using Avalonia.Threading;
using BookDB.Database.Repositories;
using BookDB.Models;
using BookDB.ViewModels.Components;

namespace BookDB.ViewModels.Pages;

public class BooksViewModel : ViewModelBase
{
  public PagerControlViewModel Pager { get; } = new() { TotalPages = 1 };

  // Debounces UpdatePage so rapid MaxRows changes result in a single
  // update, fired 0.1s after the last change.
  private readonly DispatcherTimer _updatePageTimer =
      new() { Interval = TimeSpan.FromMilliseconds(100) };

  public int MaxRows
  {
    get;
    set
    {
      Debug.Print($"old: {field}, new: {value}");
      if (value < 1) return;
      if (SetProperty(ref field, value))
      {
        Pager.ElementsPerPage = value;
        RequestUpdatePage();
      }
    }
  } = 1;

  public ObservableCollection<BookRecord> BookRecords { get; set; }

  public BooksViewModel()
  {
    BookRecords = [new BookRecord()];

    Pager.TotalElements = BooksRepository.GetCount();
    Pager.PropertyChanged += (_, e) =>
    {
      if (e.PropertyName == nameof(PagerControlViewModel.CurrentPage))
      {
        Debug.Print("changed page to {0}", Pager.CurrentPage);
        // Add any logic needed when the page changes
        // (e.g., reload data for the new page)
      }
    };

    _updatePageTimer.Tick += (_, _) =>
    {
      _updatePageTimer.Stop();
      UpdatePage();
    };
  }

  public void RequestUpdatePage()
  {
    // Start() is a no-op while already running, so Stop() first to reset
    // the 0.1s window on every change.
    _updatePageTimer.Stop();
    _updatePageTimer.Start();
  }

  public void UpdatePage()
  {
    Debug.Print($"Updating, {Pager.PageOffset}");
    List<BookRecord> records =
        BooksRepository.GetPage((int)Pager.PageOffset, MaxRows);

    BookRecords.Clear();
    foreach (BookRecord record in records)
    {
      BookRecords.Add(record);
    }
  }
}
