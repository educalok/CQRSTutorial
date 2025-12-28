using Application.DTOs;
using Infrastructure.IRepository;

namespace Application.Queries
{
    public class GetAllEmployeesQueryHandler(IEmployeeRepository repository)
    {
        private readonly IEmployeeRepository _repository = repository;

        public List<AddEmployeeCommand> Handle(GetAllEmployeesQuery query)
        {
            var employees = _repository.GetAllEmployees();

            return employees.Select(e => new AddEmployeeCommand
            {
                Name = e.Name,
                Age = e.Age
            }).ToList();
        }
    }
}