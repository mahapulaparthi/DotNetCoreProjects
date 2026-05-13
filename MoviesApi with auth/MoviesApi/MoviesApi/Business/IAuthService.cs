using MoviesApi.Dtos;

namespace MoviesApi.Business
{
    public interface IAuthService
    {
        public bool RegisterUser(RegisterUserDto registerUserDto);
        public string Login(LoginDto loginDto);
    }
}
