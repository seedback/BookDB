using System.Globalization;
using Avalonia;
using BookDB.Lang;
using BookDB.ViewModels;
using BookDB.Views;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using BookDB.Database;

namespace BookDB;

public partial class App : Application
{
  public override void Initialize()
  {
    AvaloniaXamlLoader.Load(this);
  }

  public override void OnFrameworkInitializationCompleted()
  {
    Lang.Resources.Culture = new CultureInfo("nb-NO");

    if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
    {
      desktop.MainWindow = new MainWindow { DataContext = new MainViewModel() };
    }

    DatabaseInitializer.Initialize();

    base.OnFrameworkInitializationCompleted();
  }

  public void SwitchLanguage(string cultureCode)
  {
    Lang.Resources.Culture = new CultureInfo(cultureCode);
  }
}
