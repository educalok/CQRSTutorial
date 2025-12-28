using Core.Domain;
using Infrastructure.IRepository;

namespace Infrastructure.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private static readonly List<Employee> employees = new List<Employee>
            {
                new Employee {  Name = "Alice", Age = 30 },
                new Employee { Name = "Bob", Age = 25 },
                new Employee {  Name = "Charlie", Age = 35 }
            };

        public List<Employee> GetAllEmployees()
        {
            return employees;
        }

        public void AddEmployee(Employee employee)
        {
            employees.Add(employee);
        }

    }
}
