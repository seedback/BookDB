using System.Xml.Serialization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using BookDB.ViewModels;

namespace BookDB.Views;

public partial class MainWindow : Window
{
  public MainWindow()
  {
    InitializeComponent();
  }

  private void SwitchToEnglish(object sender, RoutedEventArgs e)
  {
    if (DataContext is MainViewModel vm)
    {
      vm.Locale.ChangeCulture("en-US");
    }
  }

  private void SwitchToNorwegian(object sender, RoutedEventArgs e)
  {
    if (DataContext is MainViewModel vm)
    {
      vm.Locale.ChangeCulture("nb-NO");
    }
  }
}
