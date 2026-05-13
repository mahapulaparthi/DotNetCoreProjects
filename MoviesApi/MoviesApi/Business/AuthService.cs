using AutoMapper;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using MoviesApi.Dtos;
using MoviesApi.Exceptions;
using MoviesApi.Repository.Repository.Models;
using MoviesApi.Repository.Repository.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MoviesApi.Business
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _config;
        private readonly IAuthRepository _authRepository;
        public AuthService(IAuthRepository authRepository, IConfiguration config)
        {
            _authRepository = authRepository;
            _config = config;
        }
        public string Login(LoginDto loginDto)
        {
            var user = _authRepository.GetUser(loginDto.UserName);

            if (user == null)
                throw new InvalidUserDetailsException("User not found.");

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.HashedPassword);

            if (!isPasswordValid)
                throw new InvalidUserDetailsException("Username or Password is invalid.");

            return GenerateJwtToken(user);
        }

        public bool RegisterUser(RegisterUserDto registerUserDto)
        {
            bool status = _authRepository.CheckUser(registerUserDto.UserName);
            if (!status)
            {
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(registerUserDto.Password);
                User user = new User
                {
                    UserName = registerUserDto.UserName,
                    Email = registerUserDto.Email,
                    HashedPassword = hashedPassword,
                    Role = registerUserDto.Role
                };
                status = _authRepository.RegisterUser(user);
            }
            return status;
        }
        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
