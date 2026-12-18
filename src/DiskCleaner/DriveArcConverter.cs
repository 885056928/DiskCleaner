using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace DiskCleaner;

internal sealed class DriveArcConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        const double radius = 50;
        var center = new Point(56, 56);
        var percent = (double)value;
        if (percent <= 0)
        {
            return Geometry.Empty;
        }

        // 完整圆周的起点与终点重合，单个 ArcSegment 无法显示整圈。
        if (percent >= 100)
        {
            return new EllipseGeometry(center, radius, radius);
        }

        var angle = percent * Math.Tau / 100;
        var end = new Point(center.X + radius * Math.Sin(angle), center.Y - radius * Math.Cos(angle));
        var arc = new StreamGeometry();
        using (var context = arc.Open())
        {
            context.BeginFigure(new Point(center.X, center.Y - radius), false, false);
            context.ArcTo(end, new Size(radius, radius), 0, percent > 50, SweepDirection.Clockwise, true, false);
        }

        arc.Freeze();
        return arc;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
