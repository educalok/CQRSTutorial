using Application.Commands;
using Application.DTOs;
using Application.Queries;
using Core.Domain;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController(
        AddEmployeeCommandHandler addHandler,
        GetAllEmployeesQueryHandler getAllHandler) : ControllerBase
    {
        private readonly AddEmployeeCommandHandler _addHandler = addHandler;
        private readonly GetAllEmployeesQueryHandler _getAllHandler = getAllHandler;

        [HttpGet]
        public IActionResult GetAll()
        {
            var query = new GetAllEmployeesQuery();
            var employees = _getAllHandler.Handle(query);
            return Ok(employees);
        }

        [HttpPost]
        public IActionResult AddEmployee([FromBody] AddEmployeeDto dto)
        {
            var command = new AddEmployeeCommand
            {
                Name = dto.Name,
                Age = dto.Age,
            };

            _addHandler.Handle(command);
            return Ok();
        }
    }
}