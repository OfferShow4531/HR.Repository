namespace HR.LeaveManagement.BlazorUI.Pages
{
    public partial class Logout
    {
        private bool IsLoading { get; set; }
        protected override async Task OnInitializedAsync()
        {
            IsLoading = true;
            try
            {
                await authService.Logout();
                navManager.NavigateTo("/");
            }
            catch(Exception ex)
            {
                throw new Exception($"Something went wrong {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}