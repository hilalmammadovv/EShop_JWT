using EShop.Application.Repositories.Common;
using AppUserEntity = EShop.Domain.Entities.Concretes.AppUser;

namespace EShop.Application.Repositories;

public interface IAppUserReadRepository : IReadGenericRepository<AppUserEntity>
{
    Task<AppUserEntity?> GetByUsernameAsync(string username);
    Task<AppUserEntity?> GetByResetTokenAsync(string token);
    Task<bool> IsUsernameExistsAsync(string username);
    Task<bool> IsEmailExistsAsync(string email);
}
