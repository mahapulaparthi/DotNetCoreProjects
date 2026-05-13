using CMD.Clinics.API.DTOs.Clinics;
using CMD.Clinics.Repositories.Models.Clinics;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace CMD.Clinics.Repository.Services.Clinics
{
    public class ClinicDbContext : DbContext
    {
        // Constructor for initializing the context with options
        /// <summary>
        /// Initializes a new instance of the ClinicDbContext class with the provided options.
        /// </summary>
        /// <param name="options">The options for configuring the database context.</param>
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options) { }

        // DbSets representing the tables in the database
        /// <summary>
        /// Gets or sets the collection of clinics in the database.
        /// </summary>
        public DbSet<ClinicModel> Clinics { get; set; }

        /// <summary>
        /// Gets or sets the collection of addresses in the database.
        /// </summary>
        public DbSet<ClinicAddressModel> ClinicAddresses { get; set; }

        /// <summary>
        /// Gets or sets the collection of contacts in the database.
        /// </summary>
        public DbSet<ClinicContactModel> ClinicContacts { get; set; }

        /// <summary>
        /// Gets or sets the collection of clinic schedules in the database.
        /// </summary>
        public DbSet<ClinicScheduleModel> ClincSchedules { get; set; }

        /// <summary>
        /// Gets or sets the collection of departments in the database.
        /// </summary>
        //public DbSet<ClinicDepartmentModel> ClinicDepartments { get; set; }

        /// <summary>
        /// Gets or sets the collection of services in the database.
        /// </summary>
        public DbSet<ClinicServiceModel> ClinicServices { get; set; }

        // Configuring the model relationships
        /// <summary>
        /// Configures the relationships between the entities in the database.
        /// This method is called by Entity Framework during model creation.
        /// </summary>
        /// <param name="modelBuilder">The model builder to configure the entity relationships.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // Calls the base class method to apply default configurations.

            // Configuring one-to-one relationship between Clinic and Address
            modelBuilder.Entity<ClinicModel>()
                .HasOne(c => c.Address)        // A Clinic has one Address
                .WithOne(a => a.Clinic)        // An Address has one Clinic
                .HasForeignKey<ClinicAddressModel>(a => a.ClinicId); // ClinicId is the foreign key in Address

            // Configuring one-to-one relationship between Clinic and Contact
            modelBuilder.Entity<ClinicModel>()
                .HasOne(c => c.Contact)        // A Clinic has one Contact
                .WithOne(a => a.Clinic)        // A Contact has one Clinic
                .HasForeignKey<ClinicContactModel>(a => a.ClinicId); // ClinicId is the foreign key in Contact

            // Configuring one-to-many relationship between Clinic and Department
            //modelBuilder.Entity<ClinicDepartmentModel>()
            //    .HasOne(d => d.Clinic)          // A Department has one Clinic
            //    .WithMany(c => c.Departments)   // A Clinic has many Departments
            //    .HasForeignKey(d => d.ClinicId); // ClinicId is the foreign key in Department

            // Configuring one-to-many relationship between Clinic and ClinicSchedule
            modelBuilder.Entity<ClinicModel>()
                .HasOne(c => c.Schedule)          // A ClinicSchedule has one Clinic
                .WithOne(s => s.Clinic)     // A Clinic has ClinicSchedules
                .HasForeignKey<ClinicScheduleModel>(a => a.ClinicId);// ClinicId is the foreign key in ClinicSchedule

            // Configuring conversion for the Day property (Enum to String and back)
            //modelBuilder.Entity<ClinicScheduleModel>(entity =>
            //{
            //    entity.Property(e => e.Day)
            //        .HasConversion(
            //            v => v.ToString(),          // Convert DayOfWeek Enum to String for storage
            //            v => (DayOfWeek)Enum.Parse(typeof(DayOfWeek), v) // Convert String back to DayOfWeek Enum
            //        )
            //        .IsRequired(); // The Day property is required
            //});

            // Configuring one-to-many relationship between Clinic and Service
            modelBuilder.Entity<ClinicServiceModel>()
                .HasOne(s => s.Clinic)          // A Service has one Clinic
                .WithMany(c => c.Services)      // A Clinic has many Services
                .HasForeignKey(s => s.ClinicId); // ClinicId is the foreign key in Service

            // Configuring conversion for the ServiceType property (Enum to String and back)
            //modelBuilder.Entity<ClinicServiceModel>()
            //    .Property(s => s.ServiceType)
            //    .HasConversion(
            //        v => v.ToString(),               // Convert ServiceType Enum to String (e.g., "Consultation")
            //        v => (ClinicServiceType)Enum.Parse(typeof(ClinicServiceType), v) // Convert String back to ServiceType Enum
            //    );
        }
    }
}
