using Core.Domain;

namespace Infrastructure.IRepository
{
    public interface IEmployeeRepository
    {
        List<Employee> GetAllEmployees();

        void AddEmployee(Employee employee);
    }
}
