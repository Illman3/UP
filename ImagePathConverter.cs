using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace VeloDrive;

public sealed class ImagePathConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not string path || string.IsNullOrWhiteSpace(path)) return Binding.DoNothing;
        var relative = path.TrimStart('\\','/').Replace('/', System.IO.Path.DirectorySeparatorChar).Replace('\\', System.IO.Path.DirectorySeparatorChar);
        var full = System.IO.Path.Combine(AppContext.BaseDirectory, relative);
        if (!System.IO.File.Exists(full)) return Binding.DoNothing;
        return new BitmapImage(new Uri(full, UriKind.Absolute));
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
}
