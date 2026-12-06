using Blazored.Toast.Services;
using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveTypes;
using Microsoft.AspNetCore.Components;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveTypes
{
    public partial class Create
    {
        [Inject]
        NavigationManager _navManager { get; set; } = default!;
        [Inject]
        ILeaveTypeService _client { get; set; } = default!;
        [Inject]
        IToastService toastService { get; set; }
        public string Message { get; private set; } = string.Empty;

        LeaveTypeVM leaveType = new LeaveTypeVM();
        async Task CreateLeaveType()
        {
            var response = await _client.CreateLeaveType(leaveType);
            if (response.Success)
            {
                toastService.ShowSuccess("Leave Type created Successfully!");
                _navManager.NavigateTo("/leavetypes/");
            }

            Message = response.Message;
        }
    }
}