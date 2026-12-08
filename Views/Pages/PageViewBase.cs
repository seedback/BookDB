using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using BookDB.Services;

namespace BookDB.Views.Pages;

public abstract class PageViewBase : UserControl
{
  protected abstract string TableKey { get; }
  protected abstract TableView LayoutTable { get; }

  // Debounces saving so a drag gesture (many Width changes) results in a single write.
  private readonly DispatcherTimer _saveLayoutTimer =
      new() { Interval = TimeSpan.FromMilliseconds(500) };

  public PageViewBase()
  {
    _saveLayoutTimer.Tick += (_, _) =>
    {
      _saveLayoutTimer.Stop();
      SaveColumnLayout();
    };

    Loaded += OnLoaded;
    Unloaded += OnUnloaded;
  }

  private void OnLoaded(object? sender, RoutedEventArgs e)
  {
    RestoreColumnLayout();

    foreach (var column in LayoutTable.Columns)
      column.PropertyChanged += OnColumnPropertyChanged;
  }

  private void OnUnloaded(object? sender, RoutedEventArgs e)
  {
    foreach (var column in LayoutTable.Columns)
      column.PropertyChanged -= OnColumnPropertyChanged;

    _saveLayoutTimer.Stop();
    SaveColumnLayout();
  }

  private void OnColumnPropertyChanged(object? sender,
                                       AvaloniaPropertyChangedEventArgs e)
  {
    if (e.Property == TableViewColumn.WidthProperty)
      _saveLayoutTimer.Start();
  }

  private void RestoreColumnLayout()
  {
    var savedWidths = TableColumnLayoutService.LoadColumnWidths(TableKey);

    foreach (var column in LayoutTable.Columns)
    {
      if (column.CanUserResize == false)
        continue;
      if (column.Header is string header)
      {
        var width = savedWidths.GetValueOrDefault(header, 200.0);
        column.Width = new GridLength(width, GridUnitType.Pixel);
      }
    }
  }

  private void SaveColumnLayout()
  {
    var widths = new Dictionary<string, double>();
    foreach (var column in LayoutTable.Columns)
    {
      if (column.CanUserResize == false)
        continue;
      if (column.Header is string header)
        widths[header] = column.ActualWidth;
    }

    TableColumnLayoutService.SaveColumnWidths(TableKey, widths);
  }
}