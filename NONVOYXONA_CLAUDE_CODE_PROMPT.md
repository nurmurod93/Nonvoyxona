# Nonvoyxona CRM — Loyiha konteksti (Claude Code uchun)

## Loyiha haqida
Nonvoyxona (nonvoyxona) uchun **Desktop boshqaruv tizimi**.  
Keyinchalik **Web MVC** ga ko'chiriladi.

---

## Texnologiyalar
| Qatlam | Texnologiya |
|--------|------------|
| UI | WPF (.NET 9, `net9.0-windows`) |
| Arxitektura | MVVM — `CommunityToolkit.Mvvm 8.3.2` |
| DI | `Microsoft.Extensions.Hosting` + `DependencyInjection` |
| ORM | Entity Framework Core 9 |
| Database | SQL Server LocalDB |
| IDE | Visual Studio 2022 |

---

## Solution strukturasi
```
Nonvoyxona.sln
├── Nonvoyxona.Shared/               ← BaseViewModel, Constants
│   ├── BaseViewModel.cs             ← ObservableObject (CommunityToolkit)
│   └── Constants.cs                 ← CashTypes, PaymentTypes, ClientTypes
│
├── Nonvoyxona.Core/                 ← Domain modellari va interfeyslari
│   ├── Models/Models.cs             ← Barcha entity klasslar
│   └── Interfaces/IServices.cs      ← IDashboardService, IProductionService, ISalesService, IKassaService
│
├── Nonvoyxona.Infrastructure/       ← EF Core + servislar implementatsiyasi
│   ├── Data/AppDbContext.cs          ← DbContext + Seed data
│   └── Services/Services.cs         ← DashboardService, ProductionService, SalesService, KassaService
│
└── Nonvoyxona.WPF/                  ← UI loyihasi
    ├── App.xaml / App.xaml.cs       ← DI container setup, auto-migration
    ├── Themes/
    │   ├── Colors.xaml              ← Barcha rang brush'lari
    │   └── Styles.xaml              ← Global WPF stillari
    ├── ViewModels/ViewModels.cs     ← Barcha ViewModel'lar bitta faylda
    └── Views/
        ├── MainWindow.xaml/.cs      ← Shell: topbar + sidebar + ContentControl
        ├── DashboardView.xaml/.cs   ← ✅ To'liq yozilgan
        ├── ProductionView.xaml/.cs  ← 🔧 Stub (bo'sh)
        ├── SkladView.xaml/.cs       ← 🔧 Stub (bo'sh)
        ├── SalesView.xaml/.cs       ← 🔧 Stub (bo'sh)
        ├── KassaView.xaml/.cs       ← 🔧 Stub (bo'sh)
        ├── DebtorsView.xaml/.cs     ← 🔧 Stub (bo'sh)
        └── ReportsView.xaml/.cs     ← 🔧 Stub (bo'sh)
```

---

## Ma'lumotlar bazasi — Entity'lar

```
Product          — mahsulotlar (Patir non, Somsa, Tort...)
RawMaterial      — xomashyolar (Un, Yog', Xamirturush, Tuz, Shakar, Suv)
Recipe           — retsept: 100 ta mahsulot uchun qancha xomashyo
ProductionAct    — kunlik ishlab chiqarish akti
Client           — mijozlar (Tochka, Ulgurji, Chakana)
SaleOrder        — sotuv buyurtmasi
SaleOrderItem    — buyurtma qatorlari
CashTransaction  — kassa operatsiyalari (Kirim/Chiqim, Naqd/Terminal/Click)
Supplier         — ta'minotchilar
StockMovement    — xomashyo kirim/chiqim harakati
```

### Seed data (initial):
- **5 ta mahsulot**: Patir non (2500), Oq non (2000), Somsa (4000), Tort (45000), Baranki (3000)
- **6 ta xomashyo**: Un, Yog', Xamirturush, Tuz, Shakar, Suv
- **Retseptlar**: Patir non va Oq non uchun to'liq (100 ta uchun gramm/litr)
- **3 ta mijoz**: Toshkent-1, Abdullayev B., Chilonzor
- **2 ta ta'minotchi**: Unon ombori, Yog' ta'minotchi

---

## Interfeyslari (Core/Interfaces/IServices.cs)

```csharp
IDashboardService
  GetTodaySummaryAsync()    → DashboardSummary
  GetYesterdaySummaryAsync() → DashboardSummary
  GetWeeklyRevenueAsync()   → IEnumerable<WeeklyRevenue>

IProductionService
  GetTodayActsAsync()       → IEnumerable<ProductionAct>
  CreateActAsync(productId, quantity, shift) → ProductionAct
  CanProduceAsync(productId, quantity)       → bool
  GetRequiredMaterialsAsync(productId, qty)  → Dictionary<string, decimal>

ISalesService
  GetTodayOrdersAsync()     → IEnumerable<SaleOrder>
  GetTodayRevenueAsync()    → decimal
  GetTopProductsAsync(month, year, top) → IEnumerable<(Product, int)>

IKassaService
  GetCurrentBalancesAsync() → Dictionary<string, decimal>
  GetTotalBalanceAsync()    → decimal
  GetRecentTransactionsAsync(count) → IEnumerable<CashTransaction>
  AddTransactionAsync(cashType, tranType, amount, description)
```

---

## ViewModels (WPF/ViewModels/ViewModels.cs)

Barcha ViewModel'lar **bitta faylda**. `ILoadable` interfeysi bor:
```csharp
public interface ILoadable { Task LoadAsync(); }
```

| ViewModel | Holat | Asosiy property'lar |
|-----------|-------|---------------------|
| `MainViewModel` | ✅ | `CurrentView`, `NavigateToCommand` |
| `DashboardViewModel` | ✅ | `TodayRevenue`, `TodayProduced`, `TodaySold`, `StockCount`, `NaqdBalance`, `TerminalBalance`, `ClickBalance`, `TotalBalance`, `TopProducts`, `WeeklyRevenue` |
| `ProductionViewModel` | 🔧 | `TodayActs`, `TotalProduced` |
| `SkladViewModel` | 🔧 | bo'sh |
| `SalesViewModel` | 🔧 | `Orders`, `Revenue` |
| `KassaViewModel` | 🔧 | `NaqdBalance`, `TerminalBalance`, `ClickBalance`, `Transactions` |
| `DebtorsViewModel` | 🔧 | bo'sh |
| `ReportsViewModel` | 🔧 | bo'sh |

---

## WPF Theme — rang o'zgaruvchilari (Colors.xaml)

```
AccentBrush       #C8773A   ← asosiy brand rangi (to'q sariq-jigarrang)
AccentDarkBrush   #A05A28
AccentLightBrush  #FDF3EB   ← hover, badge fon
GreenBrush        #2D6A4F
GreenLightBrush   #EAF4EC
RedBrush          #A32D2D
RedLightBrush     #FCECEA
BlueBrush         #1D4E8F
BlueLightBrush    #E8F0FA
BgPrimaryBrush    #F5F4F0   ← sahifa foni
BgSurfaceBrush    #FFFFFF   ← karta foni
BgSurface2Brush   #F0EFE9   ← metric karta foni
Text1Brush        #1A1916
Text2Brush        #6B6A64
Text3Brush        #9B9A94
BorderBrush       #E5E4DE
```

### Style kalitlari (Styles.xaml):
- `CardStyle` — oq karta, border, radius 10
- `MetricCardStyle` — kulrang fon, radius 8
- `PrimaryButtonStyle` — accent rangli tugma
- `SecondaryButtonStyle` — chegara bilan tugma
- `NavItemStyle` — sidebar navigatsiya tugmasi
- `NavItemActiveStyle` — faol nav tugma (accent fon)

---

## WPF uchun MUHIM qoidalar

> Claude Code ushbu qoidalarga qat'iy rioya qilishi kerak:

1. **`Spacing` property ishlatma** — WPF da yo'q (UWP/WinUI da bor). O'rniga `Margin` ishlat.
2. **`LetterSpacing` ishlatma** — WPF da yo'q.
3. **`xmlns:local` inline ishlatma** — `UserControl` yoki `Window` boshida e'lon qil.
4. **Har bir View alohida `.xaml` + `.xaml.cs`** — bitta `.cs` faylga yozma.
5. **`BooleanToVisibilityConverter`** — `UserControl.Resources` da `x:Key` bilan e'lon qil.
6. **Emoji unicode kod bilan yoz**: `&#x1F4CA;` (📊), `&#x1F525;` (🔥), `&#x1F4B0;` (💰) va hokazo.
7. **`ProgressBar`** ishlatish — murakkab `MultiBinding` converter o'rniga.
8. **Icon fayl kerak emas** — `.csproj` da `ApplicationIcon` qo'yma.
9. **`system:DateTime.Now` binding** uchun: `xmlns:sys="clr-namespace:System;assembly=System.Runtime"`.

---

## DI ro'yxati (App.xaml.cs)

```csharp
// DbContext
services.AddDbContext<AppDbContext>(...)

// Servislar — Scoped
services.AddScoped<IDashboardService, DashboardService>()
services.AddScoped<IProductionService, ProductionService>()
services.AddScoped<ISalesService, SalesService>()
services.AddScoped<IKassaService, KassaService>()

// ViewModels — Transient
services.AddTransient<MainViewModel>()
services.AddTransient<DashboardViewModel>()
services.AddTransient<ProductionViewModel>()
services.AddTransient<SkladViewModel>()
services.AddTransient<SalesViewModel>()
services.AddTransient<KassaViewModel>()
services.AddTransient<DebtorsViewModel>()
services.AddTransient<ReportsViewModel>()

// Window — Singleton
services.AddSingleton<MainWindow>()
```

---

## Navigation (MainViewModel)

```csharp
[RelayCommand]
private async Task NavigateTo(string page)
{
    CurrentView = page switch
    {
        "Dashboard"  => Resolve<DashboardViewModel>(),
        "Production" => Resolve<ProductionViewModel>(),
        "Sklad"      => Resolve<SkladViewModel>(),
        "Sales"      => Resolve<SalesViewModel>(),
        "Kassa"      => Resolve<KassaViewModel>(),
        "Debtors"    => Resolve<DebtorsViewModel>(),
        "Reports"    => Resolve<ReportsViewModel>(),
        _            => CurrentView
    };
    if (CurrentView is ILoadable l) await l.LoadAsync();
}
```

Sidebar tugmalari: `Command="{Binding NavigateToCommand}"` + `CommandParameter="Dashboard"` va hokazo.

---

## Keyingi bo'limlar (navbat bo'yicha)

### 1. 🔥 ProductionView — Ishlab chiqarish akti
**Maqsad:** Novvoy kunlik ishlab chiqarishni kiritadi, xomashyo avtomatik spisaniya bo'ladi.

**UI elementlari kerak:**
- Mahsulot tanlash `ComboBox` (Products dan)
- Miqdor kiritish `TextBox`
- Smena tanlash: Kunduz / Kechki `RadioButton`
- "Akt yaratish" tugmasi
- Akt yaratilinganda kerakli xomashyolarni hisoblash va ko'rsatish
- Bugungi aktlar `DataGrid` (mahsulot, miqdor, smena, vaqt)
- Jami bugun ishlab chiqarilgan metric karta

**ViewModel metodlari:** `CreateActCommand`, `CalculateRequiredCommand`

---

### 2. 🏭 SkladView — Xomashyo ombori
**Maqsad:** Xomashyo qoldiqlarini ko'rish, kirim qilish.

**UI elementlari kerak:**
- Xomashyolar ro'yxati `DataGrid` (nom, birlik, qoldiq, min norma, holat)
- Holat rangi: yashil (yetarli), sariq (kam), qizil (kritik)
- Kirim qo'shish formasi: xomashyo, miqdor, ta'minotchi, narx
- Oxirgi kirimlar ro'yxati

---

### 3. 🛒 SalesView — Savdo
**Maqsad:** Yangi sotuv buyurtmasi yaratish, bugungi savdolarni ko'rish.

**UI elementlari kerak:**
- Mijoz tanlash `ComboBox`
- Mahsulot va miqdor qo'shish (dinamik qatorlar)
- To'lov turi: Naqd / Terminal / Click / Qarz `RadioButton`
- Jami summa avtomatik hisoblanishi
- Bugungi buyurtmalar `DataGrid`

---

### 4. 💰 KassaView — Kassa
**Maqsad:** Kassa qoldiqlarini ko'rish, qo'lda kirim/chiqim qo'shish.

**UI elementlari kerak:**
- 3 ta kassa metric karta (Naqd, Terminal, Click)
- Operatsiya qo'shish formasi
- Operatsiyalar tarixi `DataGrid`

---

### 5. 📌 DebtorsView — Qarzdorlar
**Maqsad:** Kim bizga qarz, bizning qarzlarimiz.

**UI elementlari kerak:**
- Mijozlar qarzdorligi jadvali
- Ta'minotchilar qarzdorligi jadvali
- Qarz to'lash tugmasi

---

### 6. 📈 ReportsView — Hisobotlar
**Maqsad:** Oylik/haftalik tahlil.

**UI elementlari kerak:**
- Davr tanlash (oy, yil)
- Tushum grafigi (LiveCharts yoki oddiy `ItemsControl`)
- Top mahsulotlar jadvali
- Umumiy statistika kartalar

---

## Coding style qoidalari

```csharp
// ViewModel property — CommunityToolkit generator ishlatiladi
[ObservableProperty] private decimal _todayRevenue;
// → avtomatik TodayRevenue property va OnTodayRevenueChanged partial method yaratadi

// Command
[RelayCommand]
private async Task SaveAsync() { ... }
// → avtomatik SaveCommand IAsyncRelayCommand yaratadi

// Namespace — file-scoped
namespace Nonvoyxona.WPF.ViewModels;

// Null-forgiving — EF navigation property
public Product Product { get; set; } = null!;

// Collection initializer — .NET 9
public ICollection<Recipe> Recipes { get; set; } = [];
```

---

## Connection string
```
Server=(localdb)\mssqllocaldb;Database=NonvoyxonaDB;Trusted_Connection=True;
```

## Migration buyruqlari
```powershell
Add-Migration InitialCreate -Project Nonvoyxona.Infrastructure -StartupProject Nonvoyxona.WPF
Update-Database -Project Nonvoyxona.Infrastructure -StartupProject Nonvoyxona.WPF
```
