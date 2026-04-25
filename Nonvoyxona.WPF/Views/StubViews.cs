using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Nonvoyxona.WPF.Views;

public partial class ProductionView : UserControl
{
    public ProductionView() { InitializeComponent(); }
}

public partial class SkladView : UserControl
{
    public SkladView() { InitializeComponent(); }
}

public partial class SalesView : UserControl
{
    public SalesView() { InitializeComponent(); }
}

public partial class KassaView : UserControl
{
    public KassaView() { InitializeComponent(); }
}

public partial class DebtorsView : UserControl
{
    public DebtorsView() { InitializeComponent(); }
}

public partial class ReportsView : UserControl
{
    public ReportsView() { InitializeComponent(); }
}

public class StockStatusToColorConverter : System.Windows.Data.IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value?.ToString() switch
        {
            "Kritik"  => new SolidColorBrush(Color.FromRgb(163, 45,  45)),
            "Kam"     => new SolidColorBrush(Color.FromRgb(200, 130,  0)),
            _         => new SolidColorBrush(Color.FromRgb(45,  106, 79))
        };

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class BoolToPaidConverter : System.Windows.Data.IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is bool b && b ? "To'langan" : "Qarz";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class AccentBarColorConverter : System.Windows.Data.IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is bool isCurrent && isCurrent
            ? new SolidColorBrush(Color.FromRgb(200, 119, 58))
            : new SolidColorBrush(Color.FromRgb(229, 228, 222));

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
