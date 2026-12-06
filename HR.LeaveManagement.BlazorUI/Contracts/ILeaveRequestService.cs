using HR.LeaveManagement.BlazorUI.Models.LeaveRequests;
using HR.LeaveManagement.BlazorUI.Services.Base;

namespace HR.LeaveManagement.BlazorUI.Contracts
{
    public interface ILeaveRequestService
    {
        Task<EmployeeLeaveRequestViewVM> GetUserLeaveRequests();
        Task<Response<Guid>> CreateLeaveRequest(LeaveRequestVM leaveRequest);
        Task<LeaveRequestVM> GetLeaveRequest(int Id);
        Task<AdminLeaveRequestViewVM> GetAdminLeaveRequestList();
        Task DeleteLeaveRequest(int Id);
        Task<Response<Guid>> ApproveLeaveRequest(int Id, bool approved);
        Task<Response<Guid>> CancelLeaveRequest(int Id);
    }
}
