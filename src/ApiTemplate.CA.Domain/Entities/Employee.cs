namespace ApiTemplate.CA.Domain.Entities;

public class Employee
{
    public int Id { get; set; }
    public string Fio { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public DateOnly HireDate { get; set; }
    public int Salary { get; set; }

    public int DepartmentId { get; set; }
    public Department? Department { get; set; }
}