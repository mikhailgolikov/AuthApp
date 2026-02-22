using AuthorizationApplication.DTOs;
using AuthorizationApplication.Models;
using DishFirstKT.Repositories;
using Microsoft.AspNetCore.Identity;
using System.CodeDom.Compiler;

namespace DishFirstKT.Services
{
    public class UserService : IUserService
    {
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUsersRepository _usersRepository;
        private readonly IJwtProvider _jwtProvider;
        public UserService(IPasswordHasher passwordHasher, IUsersRepository usersRepository, IJwtProvider jwtProvider)
        {
            _passwordHasher = passwordHasher;
            _usersRepository = usersRepository;
            _jwtProvider = jwtProvider;
        }
        public async Task<string> Register(RegisterRequestDto registerRequestDto)
        {
            var existingUser = await _usersRepository.GetByEmail(registerRequestDto.Email);
            if (existingUser != null) { throw new Exception("EMAIL_EXISTS"); }

            var hashed = _passwordHasher.Generate(registerRequestDto.Password);

            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Email = registerRequestDto.Email,
                PasswordHash = hashed
            };

            await _usersRepository.Add(user);

            var token = _jwtProvider.GenerateToken(user);
            return token;

        }

        public async Task<string> Login(LoginRequestDto loginRequestDto)
        {
            var user = await _usersRepository.GetByEmail(loginRequestDto.Email);


            var result = _passwordHasher.Verify(loginRequestDto.Password, user.PasswordHash);

            if (user == null || result == false)
            {
                throw new Exception("INVALID_CREDENTIALS");
            }

            var token = _jwtProvider.GenerateToken(user);
            return token;

        }
    }
}
