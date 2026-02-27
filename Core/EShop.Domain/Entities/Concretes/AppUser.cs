using EShop.Domain.Entities.Abstracts;

namespace EShop.Domain.Entities.Concretes;

public class AppUser : BaseEntity
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    public string Username { get; set; }
    public string PasswordHash { get; set; }
    public string Role { get; set; }

    public string? ResetToken { get; set; }
    public DateTime? ResetTokenExpireDate { get; set; }
}
