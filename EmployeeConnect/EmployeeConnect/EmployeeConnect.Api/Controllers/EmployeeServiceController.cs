using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace EmployeeService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeServiceController : ControllerBase
    {
        [HttpGet]
        [Route("GetAllEmployees")]
        public IActionResult GetAllEmployees([FromQuery]int pageNumber = 1, [FromQuery]int pageSize=20)
        {
            if (pageNumber <= 0 || pageSize <= 0)  
            {
                return BadRequest("Page number and page size must be greater than 0.");  
            }

            try
            {
                var employees = _clinicService.GetAllClinics(pageNumber, pageSize);  
                return Created("Clinics fetched successfully", employees);  
            }
            catch (Exception ex)  
            {
                return StatusCode(500, ex.Message);  
            }
        }
    }
}
