using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Data.Converters;

namespace BookDB.Converters;

public class LocalizedStringFormatConverter : IMultiValueConverter
{
  public object? Convert(
    IList<object?> values,
    Type targetType,
    object? parameter,
    CultureInfo culture)
  {
    if (values.Count == 0 || values[0] is not string format)
      return null;

    return string.Format(
      culture,
      format,
      values.Skip(1).ToArray()
    );
  }
}