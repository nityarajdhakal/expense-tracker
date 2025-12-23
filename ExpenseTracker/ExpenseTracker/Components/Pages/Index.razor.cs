using ExpenseTracker.Models.State;
using Microsoft.AspNetCore.Components;

namespace ExpenseTracker.Components.Pages;

public partial class Index
{
    [CascadingParameter] private GlobalState _globalState { get; set; }

    protected override void OnInitialized()
    {
        NavigationManager.NavigateTo(_globalState.User == null ? "/login" : "/home");
    }
}