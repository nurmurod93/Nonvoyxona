using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nonvoyxona.Core.Interfaces;
using Nonvoyxona.Core.Models;
using Nonvoyxona.Infrastructure.Data;
using Nonvoyxona.Infrastructure.Services;
using Nonvoyxona.WPF.ViewModels;
using Nonvoyxona.WPF.Views;
using System.Windows;

namespace Nonvoyxona.WPF;

public partial class App : Application
{
    private readonly IHost _host;

    public App()
    {
        _host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                services.AddDbContext<AppDbContext>(options =>
                    options.UseSqlServer(
                    @"Server=.\SQLEXPRESS1UZ;Database=NonvoyxonaDB;Trusted_Connection=True;TrustServerCertificate=True;"));

                services.AddScoped<IDashboardService, DashboardService>();
                services.AddScoped<IProductionService, ProductionService>();
                services.AddScoped<ISalesService, SalesService>();
                services.AddScoped<IKassaService, KassaService>();
                services.AddScoped<ISkladService, SkladService>();
                services.AddScoped<IDebtorsService, DebtorsService>();
                services.AddScoped<IReportsService, ReportsService>();

                services.AddTransient<MainViewModel>();
                services.AddTransient<DashboardViewModel>();
                services.AddTransient<ProductionViewModel>();
                services.AddTransient<SkladViewModel>();
                services.AddTransient<SalesViewModel>();
                services.AddTransient<KassaViewModel>();
                services.AddTransient<DebtorsViewModel>();
                services.AddTransient<ReportsViewModel>();

                services.AddSingleton<MainWindow>();
            })
            .Build();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        await _host.StartAsync();

        using var scope = _host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();
        await SeedInitialDataAsync(db);

        var mainWindow = _host.Services.GetRequiredService<MainWindow>();
        mainWindow.Show();

        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await _host.StopAsync();
        _host.Dispose();
        base.OnExit(e);
    }

    public static T GetService<T>() where T : class
        => (Current as App)!._host.Services.GetRequiredService<T>();

    private static async Task SeedInitialDataAsync(AppDbContext db)
    {
        if (await db.Products.AnyAsync()) return;

        db.Products.AddRange(
            new Product { Name = "Patir non",         Category = "Non",       SalePrice = 2500,  IsActive = true },
            new Product { Name = "Oq non (lipioshka)", Category = "Non",       SalePrice = 2000,  IsActive = true },
            new Product { Name = "Somsa",              Category = "Somsa",     SalePrice = 4000,  IsActive = true },
            new Product { Name = "Tort",               Category = "Shirinlik", SalePrice = 45000, IsActive = true },
            new Product { Name = "Baranki",            Category = "Boshqa",    SalePrice = 3000,  IsActive = true }
        );
        await db.SaveChangesAsync();

        db.RawMaterials.AddRange(
            new RawMaterial { Name = "Un (yuqori nav)", Unit = "kg", CurrentStock = 1250,   MinStock = 200, IsActive = true },
            new RawMaterial { Name = "Yog' (o'simlik)", Unit = "L",  CurrentStock = 48,     MinStock = 20,  IsActive = true },
            new RawMaterial { Name = "Xamirturush",     Unit = "kg", CurrentStock = 12,     MinStock = 3,   IsActive = true },
            new RawMaterial { Name = "Tuz",             Unit = "kg", CurrentStock = 3.5m,   MinStock = 5,   IsActive = true },
            new RawMaterial { Name = "Shakar",          Unit = "kg", CurrentStock = 85,     MinStock = 20,  IsActive = true },
            new RawMaterial { Name = "Suv",             Unit = "L",  CurrentStock = 9999,   MinStock = 0,   IsActive = true }
        );
        await db.SaveChangesAsync();

        var un    = await db.RawMaterials.FirstAsync(m => m.Name == "Un (yuqori nav)");
        var yog   = await db.RawMaterials.FirstAsync(m => m.Name == "Yog' (o'simlik)");
        var xamir = await db.RawMaterials.FirstAsync(m => m.Name == "Xamirturush");
        var tuz   = await db.RawMaterials.FirstAsync(m => m.Name == "Tuz");
        var suv   = await db.RawMaterials.FirstAsync(m => m.Name == "Suv");
        var patir = await db.Products.FirstAsync(p => p.Name == "Patir non");
        var oqNon = await db.Products.FirstAsync(p => p.Name == "Oq non (lipioshka)");

        db.Recipes.AddRange(
            new Recipe { ProductId = patir.Id, RawMaterialId = un.Id,    QuantityPer100 = 28.5m },
            new Recipe { ProductId = patir.Id, RawMaterialId = yog.Id,   QuantityPer100 = 1.2m  },
            new Recipe { ProductId = patir.Id, RawMaterialId = xamir.Id, QuantityPer100 = 0.3m  },
            new Recipe { ProductId = patir.Id, RawMaterialId = tuz.Id,   QuantityPer100 = 0.45m },
            new Recipe { ProductId = patir.Id, RawMaterialId = suv.Id,   QuantityPer100 = 14.0m },
            new Recipe { ProductId = oqNon.Id, RawMaterialId = un.Id,    QuantityPer100 = 32.0m },
            new Recipe { ProductId = oqNon.Id, RawMaterialId = yog.Id,   QuantityPer100 = 0.8m  },
            new Recipe { ProductId = oqNon.Id, RawMaterialId = xamir.Id, QuantityPer100 = 0.35m },
            new Recipe { ProductId = oqNon.Id, RawMaterialId = tuz.Id,   QuantityPer100 = 0.52m },
            new Recipe { ProductId = oqNon.Id, RawMaterialId = suv.Id,   QuantityPer100 = 16.5m }
        );

        db.Clients.AddRange(
            new Client { Name = "Toshkent-1 do'koni", Type = "Tochka",  Phone = "+998901234567", IsActive = true },
            new Client { Name = "Abdullayev B.",       Type = "Chakana", Phone = "+998901234568", IsActive = true },
            new Client { Name = "Chilonzor bozori",    Type = "Ulgurji", Phone = "+998901234569", IsActive = true }
        );

        db.Suppliers.AddRange(
            new Supplier { Name = "Unon ombori",      Phone = "+998901234570", IsActive = true },
            new Supplier { Name = "Yog' ta'minotchi", Phone = "+998901234571", IsActive = true }
        );

        await db.SaveChangesAsync();
    }
}
