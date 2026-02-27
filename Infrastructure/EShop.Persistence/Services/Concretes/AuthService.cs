using EShop.Application.DTOS.Auth;
using EShop.Application.Repositories;
using EShop.Application.Services.Abstracts;
using AppUserEntity = EShop.Domain.Entities.Concretes.AppUser;

namespace EShop.Persistence.Services.Concretes;

public class AuthService : IAuthService
{
    private readonly IAppUserReadRepository _readRepo;
    private readonly IAppUserWriteRepository _writeRepo;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;

    public AuthService(
        IAppUserReadRepository readRepo,
        IAppUserWriteRepository writeRepo,
        ITokenService tokenService,
        IEmailService emailService)
    {
        _readRepo = readRepo;
        _writeRepo = writeRepo;
        _tokenService = tokenService;
        _emailService = emailService;
    }

    public async Task<string> RegisterAsync(AddAppUserDTO dto)
    {
        if (await _readRepo.IsUsernameExistsAsync(dto.Username!))
            throw new Exception("Bu username movcddur daha !");

        if (await _readRepo.IsEmailExistsAsync(dto.Email!))
            throw new Exception("Bu email movcuddur daha !");

        var user = new AppUserEntity
        {
            Name = dto.Name!,
            Surname = dto.Surname!,
            Email = dto.Email!,
            Username = dto.Username!,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role ?? "User"
        };

        await _writeRepo.AddAsync(user);
        await _writeRepo.SaveChangeAsync();

        return _tokenService.CreateToken(user);
    }

    public async Task<string> LoginAsync(LoginDTO dto)
    {
        var user = await _readRepo.GetByUsernameAsync(dto.Username);
        if (user == null)
            throw new Exception("User tapilmadi !");

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new Exception("Sifre yalnisdir !");

        return _tokenService.CreateToken(user);
    }

    public async Task ForgotPasswordAsync(string email)
    {
        var users = await _readRepo.GetExpressionAsync(x => x.Email == email);
        var user = users.FirstOrDefault();

        if (user == null)
            throw new Exception("Istifadeci tapilmadi !");

        user.ResetToken = Guid.NewGuid().ToString("N");
        user.ResetTokenExpireDate = DateTime.UtcNow.AddHours(1);

        _writeRepo.Update(user);
        await _writeRepo.SaveChangeAsync();

        
        await _emailService.SendAsync(
            user.Email,
            "Sifre yenileme",
            $@"<h3>Sifre yenileme telebi</h3>
               <p>Aşağıdakı token-i kopyalayıb <b>Swagger</b>-dən 
               <b>/api/Auth/reset-password</b> endpoint-inə göndərin:</p>
               <p style='background:#f4f4f4;padding:12px;font-size:16px;
                         letter-spacing:1px;border-radius:4px;'>
                 <b>{user.ResetToken}</b>
               </p>
               <p>Bu token <b>1 saat</b> etibarlıdır.</p>"
        );
    }

    public async Task ResetPasswordAsync(ResetPasswordDTO dto)
    {
        var user = await _readRepo.GetByResetTokenAsync(dto.Token);

        if (user == null)
            throw new Exception("Token etibarsizdir");

        if (user.ResetTokenExpireDate < DateTime.UtcNow)
            throw new Exception("Token muddeti bitib");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        user.ResetToken = null;
        user.ResetTokenExpireDate = null;

        _writeRepo.Update(user);
        await _writeRepo.SaveChangeAsync();
    }
}
