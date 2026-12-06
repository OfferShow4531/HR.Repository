using Blazored.Toast.Services;
using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveTypes;
using Microsoft.AspNetCore.Components;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveTypes
{
    public partial class Index
    {
        [Inject]
        public NavigationManager NavigationManager { get; set; }
        [Inject]
        public ILeaveTypeService LeaveTypeService { get; set; }
        [Inject]
        ILeaveAllocationService LeaveAllocationService { get; set; }
        [Inject]
        public IToastService toastService { get; set; }
        public List<LeaveTypeVM> LeaveTypes { get; private set; }
        public string Message { get; set; } = string.Empty;


        protected void CreateLeaveType()
        {
            NavigationManager.NavigateTo("leaveTypes/create/");
        }

        protected async Task AllocateLeaveType(int Id)
        {
            // Use leave Allocation Service here
            var response = await LeaveAllocationService.CreateLeaveAllocations(Id);
            if (!response.Success)
                Message = response.Message;
        }

        protected void EditLeaveType(int Id)
        {
            NavigationManager.NavigateTo($"/leaveTypes/edit/{Id}");
        }

        protected void DetailsLeaveType(int Id)
        {
            NavigationManager.NavigateTo($"/leaveTypes/details/{Id}");
        }

        protected async Task DeleteLeaveType(int Id)
        {
            var response = await LeaveTypeService.DeleteLeaveType(Id);
            if (response.Success)
            {
                toastService.ShowSuccess("Leave Type deleted Successfully!");
                StateHasChanged();
                await LoadLeaveTypes();
            }
            else
                Message = response.Message;
        }

        protected override async Task OnInitializedAsync()
        {
            await LoadLeaveTypes();
        }

        private async Task LoadLeaveTypes()
        {
            LeaveTypes = await LeaveTypeService.GetLeaveTypes();
        }
    }
}