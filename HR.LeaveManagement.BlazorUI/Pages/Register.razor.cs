using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models;
using Microsoft.AspNetCore.Components;

namespace HR.LeaveManagement.BlazorUI.Pages
{
    public partial class Register
    {
        public RegisterVM Model { get; set; }
        private bool IsLoading { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        public string Message { get; set; }

        [Inject]
        private IAuthenticationService AuthenticationService { get; set; }

        protected override void OnInitialized()
        {
            Model = new RegisterVM();
        }

        protected async Task HandleRegister()
        {
            IsLoading = true;
            try
            {
                var result = await AuthenticationService.RegisterAsync(Model.FirstName, Model.LastName, Model.Email, Model.UserName, Model.Password);

                if (result)
                {
                    NavigationManager.NavigateTo("/");
                }
                Message = "Something went wrong. Please, try again.";
            }
            catch(Exception)
            {
                Message = "Something went wrong. Please, try again.";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}