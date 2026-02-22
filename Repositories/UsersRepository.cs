using AuthorizationApplication.ApplicationContext;
using AuthorizationApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace DishFirstKT.Repositories
{
    public class UsersRepository : IUsersRepository
    {
        private readonly Context _context;
        public UsersRepository(Context context)
        {
            _context = context;
        }

        public async Task Add(UserEntity user)
        {

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

        }

        public async Task<UserEntity?> GetByEmail(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == email);
            return user;


        }
    }
}
