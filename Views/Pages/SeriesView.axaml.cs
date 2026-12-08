using Avalonia.Controls;
using Avalonia.Interactivity;
using BookDB.ViewModels.Pages;
using BookDB.Views.Windows.RegisteringWindows;

namespace BookDB.Views.Pages;

public partial class SeriesView : PageViewBase
{
  protected override string TableKey => "SeriesPage";
  protected override TableView LayoutTable => MainTable;

  public SeriesView()
  {
    InitializeComponent();
  }

  private async void OnRegisterNewSeriesClick(object? sender, RoutedEventArgs e)
  {
    if (TopLevel.GetTopLevel(this) is not Window owner)
      return;

    RegisterNewSeriesWindow dialog = new RegisterNewSeriesWindow();

    await dialog.ShowDialog(owner);
  }
}
