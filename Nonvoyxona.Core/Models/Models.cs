namespace Nonvoyxona.Core.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal SalePrice { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<Recipe> Recipes { get; set; } = [];
    public ICollection<ProductionAct> ProductionActs { get; set; } = [];
    public ICollection<SaleOrderItem> SaleOrderItems { get; set; } = [];
}

public class RawMaterial
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal CurrentStock { get; set; }
    public decimal MinStock { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Recipe> Recipes { get; set; } = [];
    public ICollection<StockMovement> StockMovements { get; set; } = [];
}

public class Recipe
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int RawMaterialId { get; set; }
    public decimal QuantityPer100 { get; set; }

    public Product Product { get; set; } = null!;
    public RawMaterial RawMaterial { get; set; } = null!;
}

public class ProductionAct
{
    public int Id { get; set; }
    public DateTime ActDate { get; set; } = DateTime.Today;
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public string Shift { get; set; } = "Kunduz";
    public string Status { get; set; } = "Tasdiqlangan";
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public Product Product { get; set; } = null!;
}

public class Client
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public decimal DebtAmount { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<SaleOrder> SaleOrders { get; set; } = [];
}

public class SaleOrder
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Today;
    public int ClientId { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentType { get; set; } = string.Empty;
    public bool IsPaid { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public Client Client { get; set; } = null!;
    public ICollection<SaleOrderItem> Items { get; set; } = [];
}

public class SaleOrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice => Quantity * UnitPrice;

    public SaleOrder Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}

public class CashTransaction
{
    public int Id { get; set; }
    public DateTime TransDate { get; set; } = DateTime.Now;
    public string CashType { get; set; } = string.Empty;
    public string TranType { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public int? RelatedOrderId { get; set; }
}

public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public decimal DebtToSupplier { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<StockMovement> StockMovements { get; set; } = [];
}

public class StockMovement
{
    public int Id { get; set; }
    public DateTime MovDate { get; set; } = DateTime.Now;
    public int RawMaterialId { get; set; }
    public int? SupplierId { get; set; }
    public string MoveType { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public string? Notes { get; set; }

    public RawMaterial RawMaterial { get; set; } = null!;
    public Supplier? Supplier { get; set; }
}
