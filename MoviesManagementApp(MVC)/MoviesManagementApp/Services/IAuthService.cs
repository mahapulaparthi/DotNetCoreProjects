using MoviesManagementApp.Models;

namespace MoviesManagementApp.Services
{
    public interface IAuthService
    {
        public Task<string> Login(LoginViewModel login);
        public bool Register(RegisterViewModel register);
    }
}
