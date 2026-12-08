using Avalonia.Controls;
using BookDB.ViewModels.Windows.RegisteringWindows;

namespace BookDB.Views.Windows.RegisteringWindows;

public partial class RegisterNewBookWindow : Window
{
  public RegisterNewBookWindow()
  {
    InitializeComponent();

    DataContext = new RegisterNewBookWindowViewModel();
  }
}