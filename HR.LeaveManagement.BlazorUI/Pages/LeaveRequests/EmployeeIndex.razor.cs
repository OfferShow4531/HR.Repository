using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveRequests;
using HR.LeaveManagement.BlazorUI.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveRequests
{
    public partial class EmployeeIndex
    {
        [Inject]
        ILeaveRequestService leaveRequestService { get; set; }
        [Inject]
        IJSRuntime js {  get; set; }
        [Inject]
        NavigationManager NavigationManager { get; set; }
        public EmployeeLeaveRequestViewVM Model { get; set; } = new();
        public string Message { get; set; } = string.Empty;

        protected async override Task OnInitializedAsync()
        {
            await LoadLeaveRequestTypes();
        }

        async Task CancelRequestAsync(int Id)
        {
            var confirm = await js.InvokeAsync<bool>("confirm", "Do you want to cancel this request?");
            if (confirm)
            {
                var response = await leaveRequestService.CancelLeaveRequest(Id);
                if(response.Success)
                {
                    StateHasChanged();
                    await LoadLeaveRequestTypes();
                }
                else
                {
                    Message = response.Message;
                }
            }
        }

        private async Task LoadLeaveRequestTypes()
        {
            Model = await leaveRequestService.GetUserLeaveRequests();
        }
    }
}