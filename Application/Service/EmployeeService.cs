using Application.DTOs;
using Application.IService;
using Core.Domain;
using Infrastructure.IRepository;

namespace Application.Service
{
    public class EmployeeService(IEmployeeRepository _employeeRepository) : IEmployeeService
    {
        public void AddEmployee(Employee employee)
        {
            _employeeRepository.AddEmployee(employee);
        }

        public List<EmployeeDto> GetAllEmployees()
        {
            var employees = _employeeRepository.GetAllEmployees();
            var employeeDtos = new List<EmployeeDto>();

            foreach (var employee in employees)
            {
                employeeDtos.Add(new EmployeeDto
                {
                    Age = employee.Age,
                    Name = employee.Name
                });
            }

            return employeeDtos;
        }
    }
}
