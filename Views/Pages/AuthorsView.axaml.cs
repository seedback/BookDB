using Avalonia.Controls;
using Avalonia.Interactivity;
using BookDB.Views.Windows.RegisteringWindows;

namespace BookDB.Views.Pages;

public partial class AuthorsView : PageViewBase
{
  protected override string TableKey => "AuthorsPage";
  protected override TableView LayoutTable => MainTable;
  public AuthorsView()
  {
    InitializeComponent();
  }

  private async void OnRegisterNewAuthorClick(object? sender, RoutedEventArgs e)
  {
    if (TopLevel.GetTopLevel(this) is not Window owner)
      return;

    var dialog = new RegisterNewAuthorWindow();

    await dialog.ShowDialog(owner);
  }
}
