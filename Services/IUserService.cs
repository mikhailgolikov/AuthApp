using AuthorizationApplication.DTOs;

namespace DishFirstKT.Services
{
    public interface IUserService
    {
        Task<string> Register(RegisterRequestDto registerRequestDto);
        Task<string> Login(LoginRequestDto loginRequestDto);
    }
}
