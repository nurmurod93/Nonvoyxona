using Microsoft.EntityFrameworkCore;
using Nonvoyxona.Core.Interfaces;
using Nonvoyxona.Core.Models;
using Nonvoyxona.Infrastructure.Data;

namespace Nonvoyxona.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _db;
    public DashboardService(AppDbContext db) => _db = db;

    public async Task<DashboardSummary> GetTodaySummaryAsync()
        => await GetSummaryForDateAsync(DateTime.Today);

    public async Task<DashboardSummary> GetYesterdaySummaryAsync()
        => await GetSummaryForDateAsync(DateTime.Today.AddDays(-1));

    private async Task<DashboardSummary> GetSummaryForDateAsync(DateTime date)
    {
        var revenue = await _db.SaleOrders
            .Where(o => o.OrderDate.Date == date.Date && o.IsPaid)
            .SumAsync(o => o.TotalAmount);

        var produced = await _db.ProductionActs
            .Where(a => a.ActDate.Date == date.Date)
            .SumAsync(a => a.Quantity);

        var sold = await _db.SaleOrderItems
            .Where(i => i.Order.OrderDate.Date == date.Date)
            .SumAsync(i => i.Quantity);

        var naqd     = await GetCashBalanceAsync("Naqd");
        var terminal = await GetCashBalanceAsync("Terminal");
        var click    = await GetCashBalanceAsync("Click");

        var stock = produced - sold;
        return new DashboardSummary(revenue, produced, sold, (int)stock, naqd, terminal, click);
    }

    private async Task<decimal> GetCashBalanceAsync(string cashType)
    {
        var income  = await _db.CashTransactions.Where(t => t.CashType == cashType && t.TranType == "Kirim").SumAsync(t => t.Amount);
        var expense = await _db.CashTransactions.Where(t => t.CashType == cashType && t.TranType == "Chiqim").SumAsync(t => t.Amount);
        return income - expense;
    }

    public async Task<IEnumerable<WeeklyRevenue>> GetWeeklyRevenueAsync()
    {
        var result = new List<WeeklyRevenue>();
        for (int i = 6; i >= 0; i--)
        {
            var date   = DateTime.Today.AddDays(-i);
            var amount = await _db.SaleOrders
                .Where(o => o.OrderDate.Date == date.Date && o.IsPaid)
                .SumAsync(o => o.TotalAmount);
            result.Add(new WeeklyRevenue(date, amount));
        }
        return result;
    }
}

public class ProductionService : IProductionService
{
    private readonly AppDbContext _db;
    public ProductionService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Product>> GetProductsAsync()
        => await _db.Products.Where(p => p.IsActive).OrderBy(p => p.Name).ToListAsync();

    public async Task<IEnumerable<ProductionAct>> GetTodayActsAsync()
        => await _db.ProductionActs
            .Include(a => a.Product)
            .Where(a => a.ActDate.Date == DateTime.Today)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

    public async Task<bool> CanProduceAsync(int productId, int quantity)
    {
        var required = await GetRequiredMaterialsAsync(productId, quantity);
        foreach (var (matName, needed) in required)
        {
            var mat = await _db.RawMaterials.FirstOrDefaultAsync(m => m.Name == matName);
            if (mat == null || mat.CurrentStock < needed) return false;
        }
        return true;
    }

    public async Task<Dictionary<string, decimal>> GetRequiredMaterialsAsync(int productId, int quantity)
    {
        var recipes = await _db.Recipes
            .Include(r => r.RawMaterial)
            .Where(r => r.ProductId == productId)
            .ToListAsync();

        return recipes.ToDictionary(
            r => r.RawMaterial.Name,
            r => r.QuantityPer100 * quantity / 100m
        );
    }

    public async Task<ProductionAct> CreateActAsync(int productId, int quantity, string shift)
    {
        var required = await GetRequiredMaterialsAsync(productId, quantity);
        foreach (var (matName, needed) in required)
        {
            var mat = await _db.RawMaterials.FirstAsync(m => m.Name == matName);
            mat.CurrentStock -= needed;
            _db.StockMovements.Add(new StockMovement
            {
                RawMaterialId = mat.Id,
                MoveType      = "Chiqim (Ishlab chiqarish)",
                Quantity      = needed,
                Notes         = $"Akt #{DateTime.Now:yyyyMMddHHmm}"
            });
        }

        var act = new ProductionAct
        {
            ProductId = productId,
            Quantity  = quantity,
            Shift     = shift,
            ActDate   = DateTime.Today,
            Status    = "Tasdiqlangan"
        };
        _db.ProductionActs.Add(act);
        await _db.SaveChangesAsync();
        return act;
    }
}

public class SalesService : ISalesService
{
    private readonly AppDbContext _db;
    public SalesService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Client>> GetClientsAsync()
        => await _db.Clients.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();

    public async Task<IEnumerable<Product>> GetProductsAsync()
        => await _db.Products.Where(p => p.IsActive).OrderBy(p => p.Name).ToListAsync();

    public async Task<IEnumerable<SaleOrder>> GetTodayOrdersAsync()
        => await _db.SaleOrders
            .Include(o => o.Client)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Where(o => o.OrderDate.Date == DateTime.Today)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

    public async Task<decimal> GetTodayRevenueAsync()
        => await _db.SaleOrders
            .Where(o => o.OrderDate.Date == DateTime.Today && o.IsPaid)
            .SumAsync(o => o.TotalAmount);

    public async Task<SaleOrder> CreateOrderAsync(
        int clientId,
        List<(int productId, int qty, decimal price)> items,
        string paymentType)
    {
        var order = new SaleOrder
        {
            ClientId    = clientId,
            PaymentType = paymentType,
            IsPaid      = paymentType != "Qarz",
            Items       = items.Select(i => new SaleOrderItem
            {
                ProductId = i.productId,
                Quantity  = i.qty,
                UnitPrice = i.price
            }).ToList()
        };
        order.TotalAmount = order.Items.Sum(i => i.Quantity * i.UnitPrice);
        _db.SaleOrders.Add(order);

        if (paymentType == "Qarz")
        {
            var client = await _db.Clients.FindAsync(clientId);
            if (client != null) client.DebtAmount += order.TotalAmount;
        }

        await _db.SaveChangesAsync();
        return order;
    }

    public async Task<IEnumerable<(Product product, int totalQty)>> GetTopProductsAsync(int month, int year, int top = 5)
    {
        var result = await _db.SaleOrderItems
            .Include(i => i.Product)
            .Where(i => i.Order.OrderDate.Month == month && i.Order.OrderDate.Year == year)
            .GroupBy(i => i.Product)
            .Select(g => new { Product = g.Key, TotalQty = g.Sum(x => x.Quantity) })
            .OrderByDescending(x => x.TotalQty)
            .Take(top)
            .ToListAsync();

        return result.Select(x => (x.Product, x.TotalQty));
    }
}

public class KassaService : IKassaService
{
    private readonly AppDbContext _db;
    public KassaService(AppDbContext db) => _db = db;

    public async Task<Dictionary<string, decimal>> GetCurrentBalancesAsync()
    {
        var types  = new[] { "Naqd", "Terminal", "Click" };
        var result = new Dictionary<string, decimal>();
        foreach (var t in types)
        {
            var inc = await _db.CashTransactions.Where(x => x.CashType == t && x.TranType == "Kirim").SumAsync(x => x.Amount);
            var exp = await _db.CashTransactions.Where(x => x.CashType == t && x.TranType == "Chiqim").SumAsync(x => x.Amount);
            result[t] = inc - exp;
        }
        return result;
    }

    public async Task<decimal> GetTotalBalanceAsync()
    {
        var balances = await GetCurrentBalancesAsync();
        return balances.Values.Sum();
    }

    public async Task AddTransactionAsync(string cashType, string tranType, decimal amount, string description, int? orderId = null)
    {
        _db.CashTransactions.Add(new CashTransaction
        {
            CashType       = cashType,
            TranType       = tranType,
            Amount         = amount,
            Description    = description,
            RelatedOrderId = orderId
        });
        await _db.SaveChangesAsync();
    }

    public async Task<IEnumerable<CashTransaction>> GetRecentTransactionsAsync(int count = 20)
        => await _db.CashTransactions
            .OrderByDescending(t => t.TransDate)
            .Take(count)
            .ToListAsync();
}

public class SkladService : ISkladService
{
    private readonly AppDbContext _db;
    public SkladService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<RawMaterial>> GetRawMaterialsAsync()
        => await _db.RawMaterials.Where(m => m.IsActive).OrderBy(m => m.Name).ToListAsync();

    public async Task<IEnumerable<Supplier>> GetSuppliersAsync()
        => await _db.Suppliers.Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync();

    public async Task<IEnumerable<StockMovement>> GetRecentMovementsAsync(int count = 20)
        => await _db.StockMovements
            .Include(m => m.RawMaterial)
            .Include(m => m.Supplier)
            .OrderByDescending(m => m.MovDate)
            .Take(count)
            .ToListAsync();

    public async Task AddStockInAsync(int materialId, int? supplierId, decimal quantity, decimal? unitPrice, string? notes)
    {
        var mat = await _db.RawMaterials.FindAsync(materialId);
        if (mat != null) mat.CurrentStock += quantity;

        if (supplierId.HasValue && unitPrice.HasValue)
        {
            var supplier = await _db.Suppliers.FindAsync(supplierId.Value);
            if (supplier != null) supplier.DebtToSupplier += quantity * unitPrice.Value;
        }

        _db.StockMovements.Add(new StockMovement
        {
            RawMaterialId = materialId,
            SupplierId    = supplierId,
            MoveType      = "Kirim",
            Quantity      = quantity,
            UnitPrice     = unitPrice,
            Notes         = notes
        });

        await _db.SaveChangesAsync();
    }
}

public class DebtorsService : IDebtorsService
{
    private readonly AppDbContext _db;
    public DebtorsService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Client>> GetClientsWithDebtAsync()
        => await _db.Clients
            .Where(c => c.DebtAmount > 0 && c.IsActive)
            .OrderByDescending(c => c.DebtAmount)
            .ToListAsync();

    public async Task<IEnumerable<Supplier>> GetSuppliersWithDebtAsync()
        => await _db.Suppliers
            .Where(s => s.DebtToSupplier > 0 && s.IsActive)
            .OrderByDescending(s => s.DebtToSupplier)
            .ToListAsync();

    public async Task PayClientDebtAsync(int clientId, decimal amount, string cashType)
    {
        var client = await _db.Clients.FindAsync(clientId);
        if (client == null) return;
        client.DebtAmount = Math.Max(0, client.DebtAmount - amount);
        _db.CashTransactions.Add(new CashTransaction
        {
            CashType    = cashType,
            TranType    = "Kirim",
            Amount      = amount,
            Description = $"Qarz to'lovi: {client.Name}"
        });
        await _db.SaveChangesAsync();
    }

    public async Task PaySupplierDebtAsync(int supplierId, decimal amount, string cashType)
    {
        var supplier = await _db.Suppliers.FindAsync(supplierId);
        if (supplier == null) return;
        supplier.DebtToSupplier = Math.Max(0, supplier.DebtToSupplier - amount);
        _db.CashTransactions.Add(new CashTransaction
        {
            CashType    = cashType,
            TranType    = "Chiqim",
            Amount      = amount,
            Description = $"Ta'minotchi to'lovi: {supplier.Name}"
        });
        await _db.SaveChangesAsync();
    }
}

public class ReportsService : IReportsService
{
    private readonly AppDbContext _db;
    public ReportsService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<MonthlyRevenue>> GetMonthlyRevenueAsync(int year)
    {
        var names  = new[] { "Yan", "Fev", "Mar", "Apr", "May", "Iyun", "Iyul", "Avg", "Sen", "Okt", "Noy", "Dek" };
        var result = new List<MonthlyRevenue>();
        for (int m = 1; m <= 12; m++)
        {
            var amount = await _db.SaleOrders
                .Where(o => o.OrderDate.Month == m && o.OrderDate.Year == year && o.IsPaid)
                .SumAsync(o => o.TotalAmount);
            result.Add(new MonthlyRevenue(m, names[m - 1], amount));
        }
        return result;
    }

    public async Task<IEnumerable<(Product product, int totalQty)>> GetTopProductsAsync(int month, int year, int top = 10)
    {
        var result = await _db.SaleOrderItems
            .Include(i => i.Product)
            .Where(i => i.Order.OrderDate.Month == month && i.Order.OrderDate.Year == year)
            .GroupBy(i => i.Product)
            .Select(g => new { Product = g.Key, TotalQty = g.Sum(x => x.Quantity) })
            .OrderByDescending(x => x.TotalQty)
            .Take(top)
            .ToListAsync();
        return result.Select(x => (x.Product, x.TotalQty));
    }

    public async Task<ReportSummary> GetMonthlySummaryAsync(int month, int year)
    {
        var revenue = await _db.SaleOrders
            .Where(o => o.OrderDate.Month == month && o.OrderDate.Year == year && o.IsPaid)
            .SumAsync(o => o.TotalAmount);

        var produced = await _db.ProductionActs
            .Where(a => a.ActDate.Month == month && a.ActDate.Year == year)
            .SumAsync(a => a.Quantity);

        var sold = await _db.SaleOrderItems
            .Where(i => i.Order.OrderDate.Month == month && i.Order.OrderDate.Year == year)
            .SumAsync(i => i.Quantity);

        var orderCount = await _db.SaleOrders
            .Where(o => o.OrderDate.Month == month && o.OrderDate.Year == year)
            .CountAsync();

        return new ReportSummary(revenue, produced, sold, orderCount);
    }
}
