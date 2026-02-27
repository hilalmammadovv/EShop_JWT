using EShop.Application.Repositories;
using EShop.Persistence.Datas;
using EShop.Persistence.Repositories.Common;
using Microsoft.EntityFrameworkCore;
using AppUserEntity = EShop.Domain.Entities.Concretes.AppUser;

namespace EShop.Persistence.Repositories.AppUser;

public class AppUserReadRepository : ReadGenericRepository<AppUserEntity>, IAppUserReadRepository
{
    public AppUserReadRepository(AppDbContext dbContext) : base(dbContext) { }

    public async Task<AppUserEntity?> GetByUsernameAsync(string username)
        => await _table.FirstOrDefaultAsync(x => x.Username == username);

    public async Task<AppUserEntity?> GetByResetTokenAsync(string token)
        => await _table.FirstOrDefaultAsync(x => x.ResetToken == token);

    public async Task<bool> IsUsernameExistsAsync(string username)
        => await _table.AnyAsync(x => x.Username == username);

    public async Task<bool> IsEmailExistsAsync(string email)
        => await _table.AnyAsync(x => x.Email == email);
}
