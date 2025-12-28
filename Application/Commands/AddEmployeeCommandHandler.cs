using Application.DTOs;
using Core.Domain;
using Infrastructure.IRepository;

namespace Application.Commands
{
    public class AddEmployeeCommandHandler(IEmployeeRepository repository)
    {
        private readonly IEmployeeRepository _repository = repository;

        public void Handle(AddEmployeeCommand command)
        {
            var employee = new Employee
            {
                Name = command.Name,
                Age = command.Age
            };

            _repository.AddEmployee(employee);
        }
    }
}