using EmployeeConnect.Repository.Models.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeConnect.Repository.Services.Employees
{
    public class EmployeeConnectDBContext : DbContext 
    {
        public EmployeeConnectDBContext(DbContextOptions<EmployeeConnectDBContext> options) :base(options){ }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<KycInfo> KycDetails { get; set; }
        public DbSet<OfficialInfo> EmployeeOfficialInfo { get; set; }
        public DbSet<PersonalInfo> PersonalDetails { get; set; }
        public DbSet<User> UserDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Employee)
                .WithOne(e => e.User)
                .HasForeignKey<Employee>(e => e.UserId);
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.OfficialInfo)
                .WithOne(o => o.Employee)
                .HasForeignKey<OfficialInfo>(o => o.EmpId);
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.KycInfo)
                .WithOne(k => k.Employee)
                .HasForeignKey<KycInfo>(k => k.EmpId);
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.PersonalInfo)
                .WithOne(p => p.Employee)
                .HasForeignKey<PersonalInfo>(p => p.EmpId);
        }
    }
}