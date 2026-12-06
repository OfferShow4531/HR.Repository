using Microsoft.AspNetCore.Components;

namespace HR.LeaveManagement.BlazorUI.Pages
{
    public partial class LoadingOverlay
    {
        [Parameter] public bool IsVisible { get; set; }
    }
}