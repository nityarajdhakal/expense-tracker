using ExpenseTracker.Models.State;
using ExpenseTracker.Service;
using Microsoft.AspNetCore.Components;

namespace ExpenseTracker.Components.Pages;

public partial class Login
{
    [CascadingParameter] 
    private GlobalState? GlobalState { get; set; }

    private string Username { get; set; } = string.Empty;
    
    private string Password { get; set; } = string.Empty;

    private string Currency { get; set; } = string.Empty;
    
    private string? _errorMessage = "";

    protected override void OnInitialized()
    {
        if (GlobalState != null) GlobalState.User = null;
    }

    private void LoginHandler()
    {
        try
        {
            GlobalState ??= new GlobalState();
            
            GlobalState.User = UserService.Login(Username, Password);

            GlobalState.User.Currency = Currency;
            
            NavigationManager.NavigateTo("/home");
        }
        catch (Exception e)
        {
            _errorMessage = e.Message;
            Console.WriteLine(e);
        }
    }
}