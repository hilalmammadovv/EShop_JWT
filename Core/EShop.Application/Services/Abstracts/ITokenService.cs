using AppUserEntity = EShop.Domain.Entities.Concretes.AppUser;

namespace EShop.Application.Services.Abstracts;

public interface ITokenService
{
    string CreateToken(AppUserEntity appUser);
}
