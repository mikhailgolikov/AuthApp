using AuthorizationApplication.Models;


namespace DishFirstKT.Repositories
{
    public interface IUsersRepository
    {
        Task Add(UserEntity user);
        Task<UserEntity?> GetByEmail(string email);
    }
}