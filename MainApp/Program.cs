
using Domain.Models;
using Infrastructure.Services;

var departamentService1  = new DepartamentService();

var departament1 = new Department
{
    Name = "Football",
    Description = "playing with ball"
};

var employeeService1 = new EmployeeService();

var employee1 = new Employee
{
    FirstName = "Firdavs",
    LastName = "Khudoyorov",
    Salary = 15000,
    BirthDay = "29.12.2000"
};


employeeService1.AddEmployee(employee1);


int c =  employeeService1.CountEmployee();

Console.WriteLine("======= Employee ======");
Console.WriteLine($"We have {c} employee in list");
List<Employee> employees1 = employeeService1.GetEmployee();

foreach (var item in employees1)
{
    Console.WriteLine($"{item.LastName} {item.FirstName} salary is ${item.Salary}");
}


Console.WriteLine("======= Departament ======");
departamentService1.AddDepartament(departament1);
List<Department> departments1 = departamentService1.GetDepartament();

int dCount = departamentService1.CountDepartament();

Console.WriteLine($"We have {dCount} departament in list");

foreach (var item in departments1)
{
    Console.WriteLine($"{item.Name} --- {item.Description}");
}