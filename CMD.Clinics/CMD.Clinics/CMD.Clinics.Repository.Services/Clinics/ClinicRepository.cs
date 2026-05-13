using CMD.Clinics.API.DTOs.Clinics;
using CMD.Clinics.Repositories.Models.Clinics;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Repository.Services.Clinics
{
    public class ClinicRepository : IClinicRepository
    {
        private readonly ClinicDbContext db; // The database context for accessing the clinics table

        /// <summary>
        /// Initializes a new instance of the ClinicRepository class.
        /// </summary>
        /// <param name="db">The ClinicDbContext instance used for database operations.</param>
        public ClinicRepository(ClinicDbContext db)
        {
            this.db = db; // Assign the database context to the local db variable
        }

        /// <summary>
        /// Checks whether a clinic with the given name and branch exists and is active in the database.
        /// </summary>
        /// <param name="Name">The name of the clinic.</param>
        /// <param name="Branch">The branch of the clinic.</param>
        /// <returns>True if the clinic exists and is active; otherwise, false.</returns>
        public bool CheckClinic(string Name, string Branch)
        {
            bool isExists = false; // Initializes the flag to check clinic existence

            // Query the Clinics table to find a clinic with the given name and branch
            isExists = db.Clinics
                .Where(c => c.Name.ToLower() == Name.ToLower() && c.Branch.ToLower() == Branch.ToLower())
                .Select(c => c.Status)  // Select the clinic status to determine if it's active
                .FirstOrDefault();  // Returns the first matching result or default (false)

            return isExists; // Returns true if the clinic exists and is active, otherwise false
        }

        /// <summary>
        /// Stores a new clinic in the database.
        /// </summary>
        /// <param name="clinicModel">The clinic model object to be added to the database.</param>
        /// <returns>True if the clinic is successfully stored; otherwise, false.</returns>
        public bool CreateClinic(ClinicModel clinicModel)
        {
            db.Clinics.Add(clinicModel); // Adds the clinic to the Clinics table
            db.SaveChanges(); // Saves the changes to the database
            return true; // Returns true to indicate successful storage
        }

        /// <summary>
        /// Retrieves the highest clinic code from the database, if it exists, and returns the numeric part.
        /// </summary>
        /// <returns>The highest clinic code without the "CMDCL" prefix as a long value, or null if no code exists.</returns>
        public long? GetHighestClinicCode()
        {
            long? _highestcode = null;
            // Retrieve the highest clinic code from the Clinics table, ordered in descending order
            var highestCode = db.Clinics
                .OrderByDescending(c => c.ClinicCode) // Orders the clinics by ClinicCode in descending order
                .Select(c => c.ClinicCode) // Selects the ClinicCode from the query result
                .FirstOrDefault(); // Returns the first result or default if no results are found

            if (highestCode != null && highestCode.StartsWith("CMDCL"))
            {
                // Extract the numeric part of the ClinicCode (removing the "CMDCL" prefix)
                _highestcode= long.Parse(highestCode.Substring(5)); // Parses the numeric part as a long
            }

            return _highestcode; // Returns null if no ClinicCode exists or it doesn't start with "CMDCL"
        }

        /// <summary>
        /// Retrieves a paginated list of all clinics from the database, including related entities.
        /// </summary>
        /// <param name="pageNumber">The page number to fetch.</param>
        /// <param name="pageSize">The number of clinics per page.</param>
        /// <returns>A list of clinics for the specified page.</returns>
        public List<ClinicModel> GetAllClinics(int pageNumber, int pageSize)
        {
            // Query to get a paginated list of clinics, including related entities like Address, Contact, Schedules, Departments, and Services
            return db.Clinics
                .Include(c => c.Address) // Includes the related Address model
                .Include(c => c.Contact) // Includes the related Contact model
                .Include(c => c.Schedule) // Includes the related Schedules model
                //.Include(c => c.Departments) // Includes the related Departments model
                .Include(c => c.Services) // Includes the related Services model
                .Skip((pageNumber - 1) * pageSize) // Skips the number of records based on the page number and page size
                .Take(pageSize) // Limits the number of records to the page size
                .ToList(); // Executes the query and converts the result to a list
        }
    }
}
