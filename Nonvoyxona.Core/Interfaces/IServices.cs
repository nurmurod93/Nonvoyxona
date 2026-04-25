using Nonvoyxona.Core.Models;

namespace Nonvoyxona.Core.Interfaces;

public interface IProductionService
{
    Task<IEnumerable<ProductionAct>> GetTodayActsAsync();
    Task<ProductionAct> CreateActAsync(int productId, int quantity, string shift);
    Task<bool> CanProduceAsync(int productId, int quantity);
    Task<Dictionary<string, decimal>> GetRequiredMaterialsAsync(int productId, int quantity);
    Task<IEnumerable<Product>> GetProductsAsync();
}

public interface ISalesService
{
    Task<IEnumerable<SaleOrder>> GetTodayOrdersAsync();
    Task<SaleOrder> CreateOrderAsync(int clientId, List<(int productId, int qty, decimal price)> items, string paymentType);
    Task<decimal> GetTodayRevenueAsync();
    Task<IEnumerable<(Product product, int totalQty)>> GetTopProductsAsync(int month, int year, int top = 5);
    Task<IEnumerable<Client>> GetClientsAsync();
    Task<IEnumerable<Product>> GetProductsAsync();
}

public interface IKassaService
{
    Task<Dictionary<string, decimal>> GetCurrentBalancesAsync();
    Task<decimal> GetTotalBalanceAsync();
    Task AddTransactionAsync(string cashType, string tranType, decimal amount, string description, int? orderId = null);
    Task<IEnumerable<CashTransaction>> GetRecentTransactionsAsync(int count = 20);
}

public interface IDashboardService
{
    Task<DashboardSummary> GetTodaySummaryAsync();
    Task<DashboardSummary> GetYesterdaySummaryAsync();
    Task<IEnumerable<WeeklyRevenue>> GetWeeklyRevenueAsync();
}

public interface ISkladService
{
    Task<IEnumerable<RawMaterial>> GetRawMaterialsAsync();
    Task<IEnumerable<Supplier>> GetSuppliersAsync();
    Task<IEnumerable<StockMovement>> GetRecentMovementsAsync(int count = 20);
    Task AddStockInAsync(int materialId, int? supplierId, decimal quantity, decimal? unitPrice, string? notes);
}

public interface IDebtorsService
{
    Task<IEnumerable<Client>> GetClientsWithDebtAsync();
    Task<IEnumerable<Supplier>> GetSuppliersWithDebtAsync();
    Task PayClientDebtAsync(int clientId, decimal amount, string cashType);
    Task PaySupplierDebtAsync(int supplierId, decimal amount, string cashType);
}

public interface IReportsService
{
    Task<IEnumerable<MonthlyRevenue>> GetMonthlyRevenueAsync(int year);
    Task<IEnumerable<(Product product, int totalQty)>> GetTopProductsAsync(int month, int year, int top = 10);
    Task<ReportSummary> GetMonthlySummaryAsync(int month, int year);
}

public record DashboardSummary(
    decimal Revenue,
    int ProducedCount,
    int SoldCount,
    int StockCount,
    decimal NaqdBalance,
    decimal TerminalBalance,
    decimal ClickBalance
);

public record WeeklyRevenue(DateTime Date, decimal Amount);
public record MonthlyRevenue(int Month, string MonthName, decimal Amount);
public record ReportSummary(decimal TotalRevenue, int TotalProduced, int TotalSold, int OrderCount);
