using System;
using System.Diagnostics;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using BookDB.Models;
using BookDB.ViewModels.Components;
using BookDB.ViewModels.Pages;
using BookDB.Views.Windows.RegisteringWindows;

namespace BookDB.Views.Pages;

public partial class BooksView : PageViewBase
{
  protected override string TableKey => "BooksPage";
  protected override TableView LayoutTable => MainTable;

  private PagerControlViewModel? _subscribedPager;

  public BooksView()
  {
    InitializeComponent();
    if (DataContext is BooksViewModel vm)
    {
      vm.BookRecords =
      [
          new BookRecord(),
      ];
    }

    ScrollViewer.SizeChanged += ScrollViewerSizeChangedHandler;
    Loaded += OnBooksViewLoaded;
    Unloaded += OnBooksViewUnloaded;
  }

  private void OnBooksViewLoaded(object? sender, RoutedEventArgs e)
  {
    DataContextChanged += OnBooksViewDataContextChanged;
    SubscribeToPager();
  }

  private void OnBooksViewUnloaded(object? sender, RoutedEventArgs e)
  {
    DataContextChanged -= OnBooksViewDataContextChanged;
    UnsubscribeFromPager();
  }

  private void OnBooksViewDataContextChanged(object? sender, EventArgs e)
  {
    SubscribeToPager();
  }

  private void SubscribeToPager()
  {
    UnsubscribeFromPager();
    _subscribedPager = (DataContext as BooksViewModel)?.Pager;
    if (_subscribedPager is not null)
      _subscribedPager.PagerUpdated += OnPagerUpdated;
  }

  private void UnsubscribeFromPager()
  {
    if (_subscribedPager is not null)
      _subscribedPager.PagerUpdated -= OnPagerUpdated;
    _subscribedPager = null;
  }

  private void OnPagerUpdated(object? sender, EventArgs e)
  {
    if (sender is not PagerControlViewModel pager) return;
    Debug.Print("Page offset changed to {0}", pager.PageOffset);
    if (DataContext is BooksViewModel viewModel)
    {
      viewModel.UpdatePage();
    }
  }

  private async void OnRegisterNewBookClick(object? sender, RoutedEventArgs e)
  {
    if (TopLevel.GetTopLevel(this) is not Window owner)
      return;

    RegisterNewBookWindow dialog = new();

    await dialog.ShowDialog(owner);
  }

  private void ScrollViewerSizeChangedHandler(object? sender,
                                              SizeChangedEventArgs e)
  {
    Control? firstRow = MainTable.ContainerFromIndex(0);
    if (firstRow is null) return;
    if (DataContext is not BooksViewModel) return;

    TableViewColumnHeadersPresenter? header = MainTable.GetVisualDescendants()
        .OfType<TableViewColumnHeadersPresenter>()
        .FirstOrDefault();

    if (header is null || firstRow.Bounds.Height <= 0)
      return;

    // TODO: Magic number, please clarify
    double availableHeight =
        ScrollViewer.Viewport.Height - header.Bounds.Height - 4;
    if (!double.IsFinite(availableHeight) || availableHeight <= 0)
      return;

    int maxRows = (int)(availableHeight / firstRow.Bounds.Height);

    BooksViewModel viewModel = (BooksViewModel)DataContext;

    viewModel.MaxRows = maxRows;
  }
}
