using Avalonia.Controls;
using BookDB.ViewModels.Windows.RegisteringWindow;

namespace BookDB.Views.Windows.RegisteringWindows;

public partial class RegisterNewGenreWindow : Window
{
  public RegisterNewGenreWindow()
  {
    InitializeComponent();

    DataContext = new RegisterNewGenreWindowViewModel();
  }
}