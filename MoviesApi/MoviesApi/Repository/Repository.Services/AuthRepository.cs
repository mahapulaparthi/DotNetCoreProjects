using Azure.Core;
using Microsoft.EntityFrameworkCore;
using MoviesApi.Dtos;
using MoviesApi.Repository.Repository.Models;

namespace MoviesApi.Repository.Repository.Services
{
    public class AuthRepository : IAuthRepository
    {
        private readonly MovieDbContext _db;
        public AuthRepository(MovieDbContext db)
        {
            _db = db;
        }

        public bool CheckUser(string username)
        {
            return _db.Users.Any(u => u.UserName == username);
        }

        public User GetUser(string UserName)
        {
            return _db.Users.FirstOrDefault(u => u.UserName == UserName);
        }

        public bool RegisterUser(User user)
        {
            _db.Users.Add(user);
            _db.SaveChanges();
            return true;
        }
    }
}
