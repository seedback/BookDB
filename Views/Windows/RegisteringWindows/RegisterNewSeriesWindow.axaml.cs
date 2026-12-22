using Avalonia.Controls;
using BookDB.ViewModels.Windows.RegisteringWindow;

namespace BookDB.Views.Windows.RegisteringWindows;

public partial class RegisterNewSeriesWindow : Window
{
  public RegisterNewSeriesWindow()
  {
    InitializeComponent();

    DataContext = new RegisterNewSeriesWindowViewModel();
  }
}