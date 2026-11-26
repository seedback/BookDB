using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using BookDB.Models;
using BookDB.Services;
using BookDB.ViewModels.Pages;
using BookDB.Views.Windows.RegisteringWindows;

namespace BookDB.Views.Pages;

public partial class BooksView : PageViewBase
{
  protected override string TableKey => "BooksPage";
  protected override TableView LayoutTable => MainTable;

  public BooksView()
  {
    InitializeComponent();
  }

  private async void OnRegisterNewBookClick(object? sender, RoutedEventArgs e)
  {
    if (TopLevel.GetTopLevel(this) is not Window owner)
      return;

    var dialog = new RegisterNewBookWindow();

    await dialog.ShowDialog(owner);
  }
}
