using Application.DTOs;
using Core.Domain;

namespace Application.IService
{
    public interface IEmployeeService
    {
        List<EmployeeDto> GetAllEmployees();

        void AddEmployee(Employee employee);
    }
}
