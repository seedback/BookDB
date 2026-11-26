using Avalonia.Controls;
using BookDB.ViewModels.Windows.RegisteringWindows;

namespace BookDB.Views.Windows.RegisteringWindows;

public partial class RegisterNewAuthorWindow : Window
{
  public RegisterNewAuthorWindow()
  {
    InitializeComponent();

    DataContext = new RegisterNewAuthorWindowViewModel();
  }
}