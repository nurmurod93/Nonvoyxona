using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Nonvoyxona.Core.Interfaces;
using Nonvoyxona.Core.Models;
using Nonvoyxona.Shared;
using System.Collections.ObjectModel;

namespace Nonvoyxona.WPF.ViewModels;

// ─────────────────────────────────────────────────────────────
// PRODUCTION
// ─────────────────────────────────────────────────────────────
public partial class ProductionViewModel : BaseViewModel, ILoadable
{
    private readonly IProductionService _production;

    [ObservableProperty] private List<Product> _products = [];
    [ObservableProperty] private Product? _selectedProduct;
    [ObservableProperty] private string _quantityText = "";
    [ObservableProperty] private bool _isDayShift = true;
    [ObservableProperty] private bool _isNightShift;
    [ObservableProperty] private Dictionary<string, decimal> _requiredMaterials = new();
    [ObservableProperty] private bool _hasRequiredMaterials;
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private bool _hasStatusMessage;
    [ObservableProperty] private bool _isStatusError;
    [ObservableProperty] private List<ProductionAct> _todayActs = [];
    [ObservableProperty] private int _totalProducedToday;

    public string SelectedShift => IsNightShift ? "Kechki" : "Kunduz";

    public ProductionViewModel(IProductionService production)
    {
        _production = production;
        Title = "Ishlab chiqarish";
    }

    partial void OnIsDayShiftChanged(bool value)
    {
        if (value) IsNightShift = false;
        OnPropertyChanged(nameof(SelectedShift));
    }

    partial void OnIsNightShiftChanged(bool value)
    {
        if (value) IsDayShift = false;
        OnPropertyChanged(nameof(SelectedShift));
    }

    partial void OnStatusMessageChanged(string value)
        => HasStatusMessage = !string.IsNullOrEmpty(value);

    partial void OnRequiredMaterialsChanged(Dictionary<string, decimal> value)
        => HasRequiredMaterials = value.Count > 0;

    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            Products = (await _production.GetProductsAsync()).ToList();
            var acts = await _production.GetTodayActsAsync();
            TodayActs = acts.ToList();
            TotalProducedToday = TodayActs.Sum(a => a.Quantity);
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task CalculateRequired()
    {
        if (SelectedProduct == null || !int.TryParse(QuantityText, out int qty) || qty <= 0)
        {
            StatusMessage = "Mahsulot va miqdorni kiriting!";
            IsStatusError = true;
            return;
        }
        var required    = await _production.GetRequiredMaterialsAsync(SelectedProduct.Id, qty);
        RequiredMaterials = required;
        bool canProduce = await _production.CanProduceAsync(SelectedProduct.Id, qty);
        StatusMessage   = canProduce ? "✓ Xomashyo yetarli" : "✗ Xomashyo yetarli emas!";
        IsStatusError   = !canProduce;
    }

    [RelayCommand]
    private async Task CreateAct()
    {
        if (SelectedProduct == null || !int.TryParse(QuantityText, out int qty) || qty <= 0)
        {
            StatusMessage = "Mahsulot va miqdorni kiriting!";
            IsStatusError = true;
            return;
        }
        IsBusy = true;
        try
        {
            await _production.CreateActAsync(SelectedProduct.Id, qty, SelectedShift);
            QuantityText      = "";
            RequiredMaterials = new();
            StatusMessage     = $"Akt yaratildi: {SelectedProduct.Name} — {qty} ta";
            IsStatusError     = false;
            await LoadAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Xatolik: {ex.Message}";
            IsStatusError = true;
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task Refresh() => await LoadAsync();
}

// ─────────────────────────────────────────────────────────────
// SKLAD
// ─────────────────────────────────────────────────────────────
public partial class SkladViewModel : BaseViewModel, ILoadable
{
    private readonly ISkladService _sklad;

    [ObservableProperty] private List<RawMaterialDisplay> _materials = [];
    [ObservableProperty] private List<RawMaterial> _rawMaterials = [];
    [ObservableProperty] private List<Supplier> _suppliers = [];
    [ObservableProperty] private List<StockMovement> _recentMovements = [];
    [ObservableProperty] private RawMaterial? _selectedMaterial;
    [ObservableProperty] private Supplier? _selectedSupplier;
    [ObservableProperty] private string _quantityText = "";
    [ObservableProperty] private string _unitPriceText = "";
    [ObservableProperty] private string _notes = "";
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private bool _hasStatusMessage;
    [ObservableProperty] private bool _isStatusError;

    public SkladViewModel(ISkladService sklad)
    {
        _sklad = sklad;
        Title  = "Xomashyo ombori";
    }

    partial void OnStatusMessageChanged(string value)
        => HasStatusMessage = !string.IsNullOrEmpty(value);

    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            RawMaterials    = (await _sklad.GetRawMaterialsAsync()).ToList();
            Materials       = RawMaterials.Select(m => new RawMaterialDisplay(m)).ToList();
            Suppliers       = (await _sklad.GetSuppliersAsync()).ToList();
            RecentMovements = (await _sklad.GetRecentMovementsAsync()).ToList();
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task AddStock()
    {
        if (SelectedMaterial == null || !decimal.TryParse(QuantityText, out decimal qty) || qty <= 0)
        {
            StatusMessage = "Xomashyo va miqdorni kiriting!";
            IsStatusError = true;
            return;
        }
        decimal? unitPrice = decimal.TryParse(UnitPriceText, out decimal p) && p > 0 ? p : null;
        IsBusy = true;
        try
        {
            await _sklad.AddStockInAsync(SelectedMaterial.Id, SelectedSupplier?.Id, qty, unitPrice, string.IsNullOrWhiteSpace(Notes) ? null : Notes);
            QuantityText  = "";
            UnitPriceText = "";
            Notes         = "";
            StatusMessage = $"{SelectedMaterial.Name}: +{qty:N2} {SelectedMaterial.Unit} kirim qilindi";
            IsStatusError = false;
            await LoadAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Xatolik: {ex.Message}";
            IsStatusError = true;
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task Refresh() => await LoadAsync();
}

public class RawMaterialDisplay
{
    private readonly RawMaterial _mat;
    public RawMaterialDisplay(RawMaterial mat) => _mat = mat;
    public int     Id           => _mat.Id;
    public string  Name         => _mat.Name;
    public string  Unit         => _mat.Unit;
    public decimal CurrentStock => _mat.CurrentStock;
    public decimal MinStock     => _mat.MinStock;
    public string  Status       => _mat.CurrentStock <= 0            ? "Kritik"  :
                                   _mat.CurrentStock < _mat.MinStock ? "Kam"     : "Yetarli";
}

// ─────────────────────────────────────────────────────────────
// SALES
// ─────────────────────────────────────────────────────────────
public partial class SalesViewModel : BaseViewModel, ILoadable
{
    private readonly ISalesService _sales;
    private readonly IKassaService _kassa;

    [ObservableProperty] private List<Client>  _clients  = [];
    [ObservableProperty] private List<Product> _products = [];
    [ObservableProperty] private Client?  _selectedClient;
    [ObservableProperty] private Product? _selectedProduct;
    [ObservableProperty] private string  _quantityText = "1";
    [ObservableProperty] private decimal _itemPrice;
    [ObservableProperty] private ObservableCollection<OrderItemRow> _currentItems = [];
    [ObservableProperty] private decimal _orderTotal;
    [ObservableProperty] private bool _isNaqd     = true;
    [ObservableProperty] private bool _isTerminal;
    [ObservableProperty] private bool _isClick;
    [ObservableProperty] private bool _isQarz;
    [ObservableProperty] private List<SaleOrder> _todayOrders = [];
    [ObservableProperty] private decimal _todayRevenue;
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private bool _hasStatusMessage;
    [ObservableProperty] private bool _isStatusError;

    public string SelectedPaymentType
        => IsNaqd ? "Naqd" : IsTerminal ? "Terminal" : IsClick ? "Click" : "Qarz";

    public SalesViewModel(ISalesService sales, IKassaService kassa)
    {
        _sales = sales;
        _kassa = kassa;
        Title  = "Savdo";
        _currentItems.CollectionChanged += (_, _) => OrderTotal = _currentItems.Sum(i => i.Total);
    }

    partial void OnSelectedProductChanged(Product? value)
    {
        if (value != null) ItemPrice = value.SalePrice;
    }

    partial void OnStatusMessageChanged(string value)
        => HasStatusMessage = !string.IsNullOrEmpty(value);

    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            Clients     = (await _sales.GetClientsAsync()).ToList();
            Products    = (await _sales.GetProductsAsync()).ToList();
            TodayOrders = (await _sales.GetTodayOrdersAsync()).ToList();
            TodayRevenue = await _sales.GetTodayRevenueAsync();
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private void AddItem()
    {
        if (SelectedProduct == null || !int.TryParse(QuantityText, out int qty) || qty <= 0)
        {
            StatusMessage = "Mahsulot va miqdorni kiriting!";
            IsStatusError = true;
            return;
        }
        var existing = CurrentItems.FirstOrDefault(i => i.ProductId == SelectedProduct.Id);
        if (existing != null)
        {
            CurrentItems.Remove(existing);
            CurrentItems.Add(new OrderItemRow { ProductId = existing.ProductId, ProductName = existing.ProductName, Quantity = existing.Quantity + qty, UnitPrice = ItemPrice });
        }
        else
        {
            CurrentItems.Add(new OrderItemRow { ProductId = SelectedProduct.Id, ProductName = SelectedProduct.Name, Quantity = qty, UnitPrice = ItemPrice });
        }
        QuantityText  = "1";
        StatusMessage = "";
    }

    [RelayCommand]
    private void RemoveItem(OrderItemRow item) => CurrentItems.Remove(item);

    [RelayCommand]
    private async Task CreateOrder()
    {
        if (SelectedClient == null || !CurrentItems.Any())
        {
            StatusMessage = "Mijoz va mahsulotlarni tanlang!";
            IsStatusError = true;
            return;
        }
        IsBusy = true;
        try
        {
            var items = CurrentItems.Select(i => (i.ProductId, i.Quantity, i.UnitPrice)).ToList();
            var order = await _sales.CreateOrderAsync(SelectedClient.Id, items, SelectedPaymentType);

            if (SelectedPaymentType != "Qarz")
                await _kassa.AddTransactionAsync(SelectedPaymentType, "Kirim", order.TotalAmount, $"Savdo: {SelectedClient.Name}");

            CurrentItems.Clear();
            StatusMessage = $"Buyurtma yaratildi! Summa: {order.TotalAmount:N0} so'm";
            IsStatusError = false;
            await LoadAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Xatolik: {ex.Message}";
            IsStatusError = true;
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task Refresh() => await LoadAsync();
}

public class OrderItemRow
{
    public int     ProductId   { get; set; }
    public string  ProductName { get; set; } = "";
    public int     Quantity    { get; set; }
    public decimal UnitPrice   { get; set; }
    public decimal Total       => Quantity * UnitPrice;
}

// ─────────────────────────────────────────────────────────────
// KASSA
// ─────────────────────────────────────────────────────────────
public partial class KassaViewModel : BaseViewModel, ILoadable
{
    private readonly IKassaService _kassa;

    [ObservableProperty] private decimal _naqdBalance;
    [ObservableProperty] private decimal _terminalBalance;
    [ObservableProperty] private decimal _clickBalance;
    [ObservableProperty] private decimal _totalBalance;
    [ObservableProperty] private List<CashTransaction> _recentTransactions = [];
    [ObservableProperty] private bool _isKirim    = true;
    [ObservableProperty] private bool _isChiqim;
    [ObservableProperty] private bool _isCashNaqd = true;
    [ObservableProperty] private bool _isCashTerminal;
    [ObservableProperty] private bool _isCashClick;
    [ObservableProperty] private string _amountText   = "";
    [ObservableProperty] private string _description  = "";
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private bool _hasStatusMessage;
    [ObservableProperty] private bool _isStatusError;

    public string TranType => IsChiqim ? "Chiqim" : "Kirim";
    public string CashType => IsCashTerminal ? "Terminal" : IsCashClick ? "Click" : "Naqd";

    public KassaViewModel(IKassaService kassa)
    {
        _kassa = kassa;
        Title  = "Kassa";
    }

    partial void OnIsKirimChanged(bool value)    { if (value) IsChiqim = false; OnPropertyChanged(nameof(TranType)); }
    partial void OnIsChiqimChanged(bool value)   { if (value) IsKirim  = false; OnPropertyChanged(nameof(TranType)); }
    partial void OnIsCashNaqdChanged(bool value) { if (value) { IsCashTerminal = false; IsCashClick = false; } OnPropertyChanged(nameof(CashType)); }
    partial void OnIsCashTerminalChanged(bool value) { if (value) { IsCashNaqd = false; IsCashClick = false; } OnPropertyChanged(nameof(CashType)); }
    partial void OnIsCashClickChanged(bool value)    { if (value) { IsCashNaqd = false; IsCashTerminal = false; } OnPropertyChanged(nameof(CashType)); }

    partial void OnStatusMessageChanged(string value)
        => HasStatusMessage = !string.IsNullOrEmpty(value);

    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var balances     = await _kassa.GetCurrentBalancesAsync();
            NaqdBalance      = balances.GetValueOrDefault("Naqd");
            TerminalBalance  = balances.GetValueOrDefault("Terminal");
            ClickBalance     = balances.GetValueOrDefault("Click");
            TotalBalance     = NaqdBalance + TerminalBalance + ClickBalance;
            RecentTransactions = (await _kassa.GetRecentTransactionsAsync(30)).ToList();
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task AddTransaction()
    {
        if (!decimal.TryParse(AmountText, out decimal amount) || amount <= 0 || string.IsNullOrWhiteSpace(Description))
        {
            StatusMessage = "Miqdor va izohni kiriting!";
            IsStatusError = true;
            return;
        }
        IsBusy = true;
        try
        {
            await _kassa.AddTransactionAsync(CashType, TranType, amount, Description);
            AmountText    = "";
            Description   = "";
            StatusMessage = $"{TranType}: {amount:N0} so'm {CashType}ga qo'shildi";
            IsStatusError = false;
            await LoadAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Xatolik: {ex.Message}";
            IsStatusError = true;
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task Refresh() => await LoadAsync();
}

// ─────────────────────────────────────────────────────────────
// DEBTORS
// ─────────────────────────────────────────────────────────────
public partial class DebtorsViewModel : BaseViewModel, ILoadable
{
    private readonly IDebtorsService _debtors;

    [ObservableProperty] private List<Client>   _clientDebts   = [];
    [ObservableProperty] private List<Supplier> _supplierDebts = [];
    [ObservableProperty] private decimal _totalClientDebt;
    [ObservableProperty] private decimal _totalSupplierDebt;
    [ObservableProperty] private Client?   _selectedClient;
    [ObservableProperty] private Supplier? _selectedSupplier;
    [ObservableProperty] private string _payAmountText = "";
    [ObservableProperty] private bool _isPayNaqd     = true;
    [ObservableProperty] private bool _isPayTerminal;
    [ObservableProperty] private bool _isPayClick;
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private bool _hasStatusMessage;
    [ObservableProperty] private bool _isStatusError;

    public string PayCashType => IsPayTerminal ? "Terminal" : IsPayClick ? "Click" : "Naqd";

    public DebtorsViewModel(IDebtorsService debtors)
    {
        _debtors = debtors;
        Title    = "Qarzdorlar";
    }

    partial void OnStatusMessageChanged(string value)
        => HasStatusMessage = !string.IsNullOrEmpty(value);

    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            ClientDebts       = (await _debtors.GetClientsWithDebtAsync()).ToList();
            SupplierDebts     = (await _debtors.GetSuppliersWithDebtAsync()).ToList();
            TotalClientDebt   = ClientDebts.Sum(c => c.DebtAmount);
            TotalSupplierDebt = SupplierDebts.Sum(s => s.DebtToSupplier);
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task PayClientDebt()
    {
        if (SelectedClient == null || !decimal.TryParse(PayAmountText, out decimal amount) || amount <= 0)
        {
            StatusMessage = "Mijoz va to'lov miqdorini kiriting!";
            IsStatusError = true;
            return;
        }
        IsBusy = true;
        try
        {
            await _debtors.PayClientDebtAsync(SelectedClient.Id, amount, PayCashType);
            PayAmountText = "";
            StatusMessage = $"{SelectedClient.Name}: {amount:N0} so'm qarz to'landi";
            IsStatusError = false;
            await LoadAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Xatolik: {ex.Message}";
            IsStatusError = true;
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task PaySupplierDebt()
    {
        if (SelectedSupplier == null || !decimal.TryParse(PayAmountText, out decimal amount) || amount <= 0)
        {
            StatusMessage = "Ta'minotchi va to'lov miqdorini kiriting!";
            IsStatusError = true;
            return;
        }
        IsBusy = true;
        try
        {
            await _debtors.PaySupplierDebtAsync(SelectedSupplier.Id, amount, PayCashType);
            PayAmountText = "";
            StatusMessage = $"{SelectedSupplier.Name}: {amount:N0} so'm to'landi";
            IsStatusError = false;
            await LoadAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Xatolik: {ex.Message}";
            IsStatusError = true;
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task Refresh() => await LoadAsync();
}

// ─────────────────────────────────────────────────────────────
// REPORTS
// ─────────────────────────────────────────────────────────────
public partial class ReportsViewModel : BaseViewModel, ILoadable
{
    private readonly IReportsService _reports;

    [ObservableProperty] private List<MonthItem> _monthItems      = [];
    [ObservableProperty] private MonthItem?      _selectedMonthItem;
    [ObservableProperty] private List<int>       _availableYears  = [];
    [ObservableProperty] private int             _selectedYear;
    [ObservableProperty] private decimal _totalRevenue;
    [ObservableProperty] private int     _totalProduced;
    [ObservableProperty] private int     _totalSold;
    [ObservableProperty] private int     _orderCount;
    [ObservableProperty] private List<TopProductItem>   _topProducts  = [];
    [ObservableProperty] private List<MonthlyChartItem> _monthlyChart = [];

    private int SelectedMonth => SelectedMonthItem?.Month ?? DateTime.Today.Month;

    public ReportsViewModel(IReportsService reports)
    {
        _reports = reports;
        Title    = "Hisobotlar";
        MonthItems = [
            new MonthItem(1,"Yanvar"), new MonthItem(2,"Fevral"),  new MonthItem(3,"Mart"),
            new MonthItem(4,"Aprel"), new MonthItem(5,"May"),      new MonthItem(6,"Iyun"),
            new MonthItem(7,"Iyul"),  new MonthItem(8,"Avgust"),   new MonthItem(9,"Sentabr"),
            new MonthItem(10,"Oktabr"), new MonthItem(11,"Noyabr"), new MonthItem(12,"Dekabr")
        ];
        SelectedMonthItem = MonthItems.First(m => m.Month == DateTime.Today.Month);
        SelectedYear      = DateTime.Today.Year;
        AvailableYears    = Enumerable.Range(DateTime.Today.Year - 2, 3).Reverse().ToList();
    }

    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var summary = await _reports.GetMonthlySummaryAsync(SelectedMonth, SelectedYear);
            TotalRevenue  = summary.TotalRevenue;
            TotalProduced = summary.TotalProduced;
            TotalSold     = summary.TotalSold;
            OrderCount    = summary.OrderCount;

            var topList = (await _reports.GetTopProductsAsync(SelectedMonth, SelectedYear)).ToList();
            int maxQty  = topList.Count > 0 ? topList[0].totalQty : 1;
            TopProducts = topList.Select((x, i) => new TopProductItem
            {
                Rank        = i + 1,
                Name        = x.product.Name,
                Quantity    = x.totalQty,
                MaxQuantity = maxQty > 0 ? maxQty : 1
            }).ToList();

            var monthly = (await _reports.GetMonthlyRevenueAsync(SelectedYear)).ToList();
            decimal maxAmt = monthly.Count > 0 ? monthly.Max(m => m.Amount) : 1;
            MonthlyChart = monthly.Select(m => new MonthlyChartItem
            {
                Month          = m.Month,
                MonthName      = m.MonthName,
                Amount         = m.Amount,
                BarRatio       = maxAmt > 0 ? (double)(m.Amount / maxAmt) : 0,
                IsCurrentMonth = m.Month == SelectedMonth
            }).ToList();
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task LoadReport() => await LoadAsync();
}

public record MonthItem(int Month, string Name);

public class MonthlyChartItem
{
    public int     Month          { get; set; }
    public string  MonthName      { get; set; } = "";
    public decimal Amount         { get; set; }
    public double  BarRatio       { get; set; }
    public bool    IsCurrentMonth { get; set; }
    public double  BarHeight      => BarRatio * 100;
}
