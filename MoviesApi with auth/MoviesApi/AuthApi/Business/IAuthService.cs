using AuthApi.Dtos;

namespace AuthApi.Business
{
    public interface IAuthService
    {
        public bool RegisterUser(RegisterUserDto registerUserDto);
        public string Login(LoginDto loginDto);
    }
}
