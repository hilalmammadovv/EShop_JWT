using EShop.Application.DTOS.Auth;

namespace EShop.Application.Services.Abstracts;

public interface IAuthService
{
    Task<string> RegisterAsync(AddAppUserDTO dto);
    Task<string> LoginAsync(LoginDTO dto);
    Task ForgotPasswordAsync(string email);
    Task ResetPasswordAsync(ResetPasswordDTO dto);
}
