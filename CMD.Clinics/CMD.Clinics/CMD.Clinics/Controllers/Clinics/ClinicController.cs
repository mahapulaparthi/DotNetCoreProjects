using CMD.Clinics.API.DTOs;
using CMD.Clinics.API.DTOs.Clinics;
using CMD.Clinics.Business.Services.Clinics;
using Microsoft.AspNetCore.Mvc;
// 1. Validate  Clinic Name null or not
// 2. Validate Branch name null or not
// 3. Validate Address fields null or not
// 4. Validate contact fields null or not
// 5. Validate if phone number is valid or not
// 6. Validate if email is valid or not
// 7. Declare status varaiable and assign to false
// 8. Check if Clinic is Already active
// 9. Check if Service provider is Active
// 10. Check if the Services offered are available in ServiceProvider
// 11. Convert ClinicDto to ClinicModel
// 12. Generate Cinic Code
// 13. Make the status for clinc true.
// 14. Save Appointment into database
// 15. Convert ClinicModel to Clinic
// 16. return Appointment Information with created Cliniccode
// 17. Create Exception Classes for each validation conditions
// 18. Write into NLog (Reference like BOS)
// 19. UnitTest (MsTest)
// 20. C# Doc comments with inline
// 21. Checking Code to repository
// 22. release a API

namespace CMD.Clinics.API.Services.Controllers.Clinics
{
    //[Authorize(Roles = "Admin")]
    /// <summary>
    /// Controller to handle clinic-related operations such as adding and fetching clinics.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicController : ControllerBase
    {
        private IClinicService _clinicService;  // Declare a private field for the clinic service
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();// Logger for logging messages

        /// <summary>
        /// Initializes a new instance of the <see cref="ClinicController"/> class.
        /// </summary>
        /// <param name="clinicService">The service to interact with clinic data.</param>
        public ClinicController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }

        // POST api/your/login (For authentication)
       /* [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Authenticate and return JWT token
            var token = GenerateJwtToken(request.Username);

            if (request.Username == "Maha" && request.Password == "maha001")
            {
                return Ok(new { token });
            }
            return BadRequest();
        }

        private string GenerateJwtToken(string username)
        {
            // Generate and return a JWT token
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
            };

            // Ensure the key is at least 256 bits long (32 bytes)
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("your-256-bit-secret-which-is-32-bytes-long!!"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: "SimpleAuthProject",
                audience: "SimpleAuthProjectAudience",
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
       */

        /// <summary>
        /// Adds a new clinic based on the provided <see cref="ClinicDto"/> data.
        /// </summary>
        /// <param name="clinicDto">The clinic data transfer object containing the clinic details.</param>
        /// <returns>Returns a <see cref="CreatedResult"/> if the clinic is successfully added, or a <see cref="BadRequestResult"/> if the clinic creation fails.</returns>
        //[Authorize]
        [HttpPost]  // HTTP POST method for adding a new clinic
        public async Task<IActionResult> AddClinic(ClinicDto clinicDto)
        {
            if (!ModelState.IsValid)  // Check if the model state is valid (i.e., the input data is correct)
            {
                Logger.Warn("ModelState is invalid.");  // Log a warning if the model state is invalid
                return BadRequest(ModelState);  // Return a bad request response with the invalid model state
            }

            try
            {
                Logger.Info($"Attempting to create patient for {clinicDto.Name}.");  // Log an info message about creating the clinic
                ClinicResponse clinic = null;  // Declare a variable to hold the response of adding the clinic
                clinic = _clinicService.AddClinic(clinicDto);  // Call the service to add the clinic using the provided DTO

                if (clinic != null)  // Check if the clinic was successfully added
                {
                    Logger.Info("Clinic successfully added");  // Log an info message indicating success
                    return Created("Clinic is Successfully added", clinic);  // Return a "Created" response with the clinic data
                }
                else
                {
                    Logger.Warn("Clinic was not created.");  // Log a warning if the clinic creation failed
                    return BadRequest("Clinic is not added");  // Return a bad request response if clinic was not created
                }
            }
            catch (Exception ex)  // Catch any exception that occurs during the process
            {
                Logger.Error(ex, "Error occurred while creating Patient.");  // Log the error message
                return StatusCode(500, ex.Message);  // Return a status code 500 (Internal Server Error) with the exception message
            }
        }

        /// <summary>
        /// Retrieves a paginated list of all clinics.
        /// </summary>
        /// <param name="pageNumber">The page number for pagination (defaults to 1).</param>
        /// <param name="pageSize">The page size for pagination (defaults to 10).</param>
        /// <returns>Returns a list of clinics wrapped in a <see cref="CreatedResult"/> or a <see cref="BadRequestResult"/> if pagination parameters are invalid.</returns>
        //[Authorize]
        [HttpGet]  // HTTP GET method to retrieve the list of clinics
        public async Task<IActionResult> GetAllClinics([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            Logger.Info("GetAllClinics - Start");  // Log the start of the "GetAllClinics" action

            if (pageNumber <= 0 || pageSize <= 0)  // Validate if the page number or page size is less than or equal to zero
            {
                Logger.Warn("Invalid page number or page size.");  // Log a warning if the pagination parameters are invalid
                return BadRequest("Page number and page size must be greater than 0.");  // Return a bad request response with an appropriate message
            }

            try
            {
                var clinics = _clinicService.GetAllClinics(pageNumber, pageSize);  // Call the service to fetch the list of clinics with pagination
                return Created("Clinics fetched successfully", clinics);  // Return a "Created" response with the fetched clinic data
            }
            catch (Exception ex)  // Catch any exceptions that occur during fetching the clinics
            {
                Logger.Error(ex, "Error occurred while fetching clinics.");  // Log the error message
                return StatusCode(500, ex.Message);  // Return a status code 500 (Internal Server Error) with the exception message
            }
        }
    }

}

