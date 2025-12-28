namespace Application.DTOs
{
    public class AddEmployeeCommand
    {
        public required string Name { get; set; }
        public int Age { get; set; }
    }
}
