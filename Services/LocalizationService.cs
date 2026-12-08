using CommunityToolkit.Mvvm.ComponentModel;
using System.Globalization;
using System.Resources;

namespace BookDB.Services;

public partial class LocalizationService : ObservableObject
{
  private readonly ResourceManager _resourceManager = new(
      "BookDB.Lang.Resources",
      typeof(LocalizationService).Assembly
  );

  private CultureInfo _culture = CultureInfo.CurrentUICulture;

  public string this[string key] =>
      _resourceManager.GetString(key, _culture) ?? key;

  public void ChangeCulture(string cultureCode)
  {
    _culture = new CultureInfo(cultureCode);
    OnPropertyChanged(string.Empty);
  }
}