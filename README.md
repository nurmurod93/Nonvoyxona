# Nonvoyxona CRM — WPF Desktop Ilovasi

## Texnologiyalar
- .NET 9 / WPF
- MVVM (CommunityToolkit.Mvvm)
- Entity Framework Core 9
- SQL Server LocalDB
- Dependency Injection (Microsoft.Extensions.DI)

## Loyoyiha strukturasi
```
Nonvoyxona.sln
├── Nonvoyxona.WPF          ← UI (XAML + ViewModels)
├── Nonvoyxona.Core         ← Models + Interfaces + Services
├── Nonvoyxona.Infrastructure ← DbContext + EF Migrations
└── Nonvoyxona.Shared       ← BaseViewModel + Constants
```

## Ishga tushirish

### 1. SQL Server LocalDB o'rnatish
Visual Studio 2022 bilan avtomatik o'rnatiladi.
Tekshirish: `sqllocaldb info`

### 2. NuGet paketlarini tiklash
```
dotnet restore
```

### 3. Migration yaratish (birinchi marta)
```
cd Nonvoyxona.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../Nonvoyxona.WPF
dotnet ef database update --startup-project ../Nonvoyxona.WPF
```

### 4. Ishga tushirish
Visual Studio da `Nonvoyxona.WPF` ni startup project qilib F5.

## Bo'limlar holati
| Bo'lim | Holat |
|--------|-------|
| Dashboard | ✅ Tayyor |
| Xomashyo ombori | 🔧 Keyingi qadam |
| Ishlab chiqarish akti | 🔧 Keyingi qadam |
| Savdo | 🔧 Keyingi qadam |
| Kassa | 🔧 Keyingi qadam |
| Qarzdorlar | 🔧 Keyingi qadam |
| Hisobotlar | 🔧 Keyingi qadam |
