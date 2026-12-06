using Microsoft.AspNetCore.Components;

namespace HR.LeaveManagement.BlazorUI.Layout
{
    public partial class BackToList
    {
        [Parameter, EditorRequired]
        public string Target { get; set; } = string.Empty;

        [Parameter]
        public string Text { get; set; } = "Back To List";
    }
}