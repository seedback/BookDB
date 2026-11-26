using Avalonia.Controls;
using Avalonia.Interactivity;
using BookDB.ViewModels.Pages;
using BookDB.Views.Windows.RegisteringWindows;

namespace BookDB.Views.Pages;

public partial class GenresView : PageViewBase
{
  protected override string TableKey => "GenresPage";
  protected override TableView LayoutTable => MainTable;

  public GenresView()
  {
    InitializeComponent();
  }

  private async void OnRegisterNewGenreClick(object? sender, RoutedEventArgs e)
  {
    if (TopLevel.GetTopLevel(this) is not Window owner)
      return;

    var dialog = new RegisterNewGenreWindow();

    await dialog.ShowDialog(owner);
  }
}
