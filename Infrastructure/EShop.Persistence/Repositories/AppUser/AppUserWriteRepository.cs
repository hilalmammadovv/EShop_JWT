using EShop.Application.Repositories;
using EShop.Persistence.Datas;
using EShop.Persistence.Repositories.Common;
using AppUserEntity = EShop.Domain.Entities.Concretes.AppUser;

namespace EShop.Persistence.Repositories.AppUser;

public class AppUserWriteRepository : WriteGenericRepository<AppUserEntity>, IAppUserWriteRepository
{
    public AppUserWriteRepository(AppDbContext context) : base(context) { }
}
