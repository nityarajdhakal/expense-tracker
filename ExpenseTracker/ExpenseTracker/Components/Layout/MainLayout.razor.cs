using ExpenseTracker.Models.State;
using ExpenseTracker.Service.Seed;

namespace ExpenseTracker.Components.Layout;

public partial class MainLayout
{
    private readonly GlobalState _globalState = new();

    protected override void OnInitialized()
    {
        SeedService.SeedUser();
    }

    private void LogoutHandler()
    {
        _globalState.User = null;

        NavigationManager.NavigateTo("/login");
    }
}