using BookDB.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BookDB.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
  public LocalizationService Locale { get; } = SharedLocale;

  private static LocalizationService SharedLocale { get; } = new();
}