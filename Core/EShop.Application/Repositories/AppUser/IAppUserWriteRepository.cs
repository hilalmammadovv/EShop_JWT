using EShop.Application.Repositories.Common;
using AppUserEntity = EShop.Domain.Entities.Concretes.AppUser;

namespace EShop.Application.Repositories;

public interface IAppUserWriteRepository : IWriteGenericRepository<AppUserEntity>
{
}
