using AuthApi.Repository.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthApi.Repository.Services
{
    public class AuthDbContext:DbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
