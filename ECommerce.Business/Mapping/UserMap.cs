using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Accounts;

namespace ECommerce.Business.Mapping;

public static class UserMap
{
    public static UserEntity ToEntity(this SignUpModel model, string passwordHash)
    {
        return new UserEntity
        {
            Name = model.Name,
            Email = model.Email,
            PasswordHash = passwordHash
        };
    }

    public static LoginResponseModel ToLoginResponse(this UserEntity user)
    {
        return new LoginResponseModel
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Roles = user.Roles.Select(r => r.Name).ToList()
        };
    }
}
