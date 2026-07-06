using integ_class1;
using integ_class3;
using Microsoft.AspNetCore.Mvc;
using System.Net.NetworkInformation;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/employees")]
    public class EmployeeManagementController : Controller
    {
        private readonly AppService _appService;

        public EmployeeManagementController(AppService appService)
        {
            _appService = appService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<EmployeeModel>> GetAllEmployees()
        {
            return Ok(_appService.GetList());
        }

        [HttpGet("byname/{name}")]
        public ActionResult<EmployeeModel> GetEmployeeByName(string name)
        {
            var emp = _appService.GetList().FirstOrDefault(e =>
                e.Name != null && e.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            return emp != null ? Ok(emp) : NotFound($"Employee '{name}' not found.");
        }

        [HttpPost]
        public IActionResult CreateEmployee([FromBody] EmployeeViewModel account)
        {
            if (account == null) return BadRequest("Data required.");

            _appService.ProcessEmployee(
                account.Name,
                account.Status,
                account.Details,
                account.Salary,
                account.Department
            );

            return CreatedAtAction(nameof(GetEmployeeByName), new { name = account.Name }, account);
        }

        [HttpPatch("{name}")]
        public IActionResult UpdateEmployee(string name, [FromBody] EmployeeViewModel updatedData)
        {
            if (updatedData == null) return BadRequest("Update data is required.");

            var allEmployees = _appService.GetList();
            var existingEmployee = allEmployees.FirstOrDefault(e =>
                e.Name != null && e.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (existingEmployee == null)
            {
                return NotFound($"Employee '{name}' not found.");
            }
            _appService.ProcessEmployee(
                name,
                updatedData.Status,
                updatedData.Details,
                updatedData.Salary,
                updatedData.Department
            );

            return NoContent();
        }
        [HttpDelete("{name}")]
        public IActionResult DeleteEmployee(string name)
        {
            
            var existingAccount = _appService.FetchEmployee(name);

            if (existingAccount == null)
            {
                return NotFound($"Account '{name}' not found.");
            }

        
            _appService.DeleteEmployee(name);

            return NoContent();
        }
    }
}