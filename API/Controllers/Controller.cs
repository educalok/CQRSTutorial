using Core.Domain;
using Application.IService;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs;

namespace API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController(IEmployeeService _employeeService) : ControllerBase
    {

        [HttpGet("GetAllEmployees")]
        public IActionResult GetAllEmployees()
        {
            var employees = _employeeService.GetAllEmployees();
            return Ok(employees);
        }

        [HttpPost("AddEmployee")]
        public IActionResult AddEmployee([FromBody] EmployeeDto employeeDto)
        {
            if (employeeDto == null)
            {
                return BadRequest("Employee data is null.");
            }

            var employee = new Employee
            {
                Age = employeeDto.Age,
                Name = employeeDto.Name
            };

            _employeeService.AddEmployee(employee);
            return Ok();
        }

    }
}
