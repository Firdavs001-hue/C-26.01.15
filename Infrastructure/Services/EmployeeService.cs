using Domain.Models;

namespace Infrastructure.Services;

public class EmployeeService
{
    List<Employee> employees = new List<Employee>(){};

    public List<Employee> GetEmployee()
    {
        return employees;
    }

    public void AddEmployee(Employee employee)
    {
        employees.Add(employee);
    }

    public int CountEmployee()
    {
        return employees.Count;
    }
}
