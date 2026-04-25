using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Nonvoyxona.Shared;

namespace Nonvoyxona.WPF.ViewModels;

public partial class MainViewModel : BaseViewModel
{
    private readonly IServiceProvider _services;

    [ObservableProperty]
    private BaseViewModel _currentView;

    [ObservableProperty]
    private string _activeNav = "Dashboard";

    public MainViewModel(
        IServiceProvider services,
        DashboardViewModel dashboardVm)
    {
        _services = services;
        _currentView = dashboardVm;
        Title = "Nonvoyxona CRM";
        _ = dashboardVm.LoadAsync();
    }

    [RelayCommand]
    private async Task NavigateTo(string page)
    {
        ActiveNav = page;
        CurrentView = page switch
        {
            "Dashboard"  => GetVm<DashboardViewModel>(),
            "Production" => GetVm<ProductionViewModel>(),
            "Sklad"      => GetVm<SkladViewModel>(),
            "Sales"      => GetVm<SalesViewModel>(),
            "Kassa"      => GetVm<KassaViewModel>(),
            "Debtors"    => GetVm<DebtorsViewModel>(),
            "Reports"    => GetVm<ReportsViewModel>(),
            _            => CurrentView
        };

        if (CurrentView is ILoadable loadable)
            await loadable.LoadAsync();
    }

    private T GetVm<T>() where T : BaseViewModel
        => (T)_services.GetService(typeof(T))!;
}

public interface ILoadable
{
    Task LoadAsync();
}
