using Microsoft.AspNetCore.Components;

namespace ExpenseTracker.Components.Layout;

public partial class AlertMessage
{
    [Parameter] public string Type { get; set; }

    [Parameter] public string Message { get; set; }
}