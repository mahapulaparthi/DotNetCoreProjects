using MoviesApi.Dtos;
using MoviesApi.Repository.Repository.Models;

namespace MoviesApi.Repository.Repository.Services
{
    public interface IAuthRepository
    {
        public bool RegisterUser(User user);
        public bool CheckUser(string UserName);
        public User GetUser(string UserName);
    }
}
