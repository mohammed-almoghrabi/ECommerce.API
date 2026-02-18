using ECommerce.API.Models;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.API.Repository
{
    public interface IAuthRepository
    {
        Task<IdentityResult> RegisterAsync(RegisterModel registerModel);
        Task<string> LoginAsync(LoginModel loginModel);
        Task<IdentityResult> ResetPasswordAsync(ResetPasswordModel resetPasswordModel);
    }
}
