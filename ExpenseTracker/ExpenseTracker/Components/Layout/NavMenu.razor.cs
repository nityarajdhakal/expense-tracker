using Microsoft.AspNetCore.Components;

namespace ExpenseTracker.Components.Layout;

public partial class NavMenu
{
    [Parameter] public EventCallback LogoutHandler { get; set; }
}