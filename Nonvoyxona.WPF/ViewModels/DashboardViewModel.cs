using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Nonvoyxona.Core.Interfaces;
using Nonvoyxona.Shared;

namespace Nonvoyxona.WPF.ViewModels;

public partial class DashboardViewModel : BaseViewModel, ILoadable
{
    private readonly IDashboardService _dashboard;
    private readonly ISalesService _sales;

    // Bugungi ko'rsatkichlar
    [ObservableProperty] private decimal _todayRevenue;
    [ObservableProperty] private int _todayProduced;
    [ObservableProperty] private int _todaySold;
    [ObservableProperty] private int _stockCount;

    // Kechagi ko'rsatkichlar
    [ObservableProperty] private decimal _yesterdayRevenue;
    [ObservableProperty] private int _yesterdayProduced;

    // Kassa
    [ObservableProperty] private decimal _naqdBalance;
    [ObservableProperty] private decimal _terminalBalance;
    [ObservableProperty] private decimal _clickBalance;
    [ObservableProperty] private decimal _totalBalance;

    // Delta foizlar
    [ObservableProperty] private double _revenueDelta;
    [ObservableProperty] private bool _revenueUp;

    // Top mahsulotlar
    [ObservableProperty] private List<TopProductItem> _topProducts = [];

    // Haftalik
    [ObservableProperty] private List<WeeklyRevenueItem> _weeklyRevenue = [];

    // Sana
    [ObservableProperty] private string _todayDate = DateTime.Today.ToString("dd MMMM yyyy, dddd");

    public DashboardViewModel(IDashboardService dashboard, ISalesService sales)
    {
        _dashboard = dashboard;
        _sales = sales;
        Title = "Dashboard";
    }

    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var today = await _dashboard.GetTodaySummaryAsync();
            var yesterday = await _dashboard.GetYesterdaySummaryAsync();
            var weekly = await _dashboard.GetWeeklyRevenueAsync();
            var top = await _sales.GetTopProductsAsync(DateTime.Today.Month, DateTime.Today.Year);

            TodayRevenue = today.Revenue;
            TodayProduced = today.ProducedCount;
            TodaySold = today.SoldCount;
            StockCount = today.StockCount;

            YesterdayRevenue = yesterday.Revenue;
            YesterdayProduced = yesterday.ProducedCount;

            NaqdBalance = today.NaqdBalance;
            TerminalBalance = today.TerminalBalance;
            ClickBalance = today.ClickBalance;
            TotalBalance = NaqdBalance + TerminalBalance + ClickBalance;

            if (yesterday.Revenue > 0)
            {
                RevenueDelta = (double)((today.Revenue - yesterday.Revenue) / yesterday.Revenue * 100);
                RevenueUp = RevenueDelta >= 0;
            }

            TopProducts = top.Select((x, i) => new TopProductItem
            {
                Rank = i + 1,
                Name = x.product.Name,
                Quantity = x.totalQty,
                MaxQuantity = top.FirstOrDefault().totalQty
            }).ToList();

            WeeklyRevenue = weekly.Select(w => new WeeklyRevenueItem
            {
                DayName = w.Date.ToString("ddd"),
                Amount = w.Amount
            }).ToList();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task Refresh() => await LoadAsync();
}

public class TopProductItem
{
    public int Rank { get; set; }
    public string Name { get; set; } = "";
    public int Quantity { get; set; }
    public int MaxQuantity { get; set; }
    public double BarWidth => MaxQuantity > 0 ? (double)Quantity / MaxQuantity : 0;
}

public class WeeklyRevenueItem
{
    public string DayName { get; set; } = "";
    public decimal Amount { get; set; }
}
