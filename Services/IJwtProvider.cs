using AuthorizationApplication.Models;


namespace DishFirstKT.Services
{
    public interface IJwtProvider
    {
        string GenerateToken(UserEntity userEntity);
    }
}
