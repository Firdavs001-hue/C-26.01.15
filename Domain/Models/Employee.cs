namespace Domain.Models;

public class Employee
{
    public string FirstName{get;set;} = string.Empty;
    public string LastName{get;set;} = string.Empty;
    public string BirthDay{get;set;}= string.Empty;
    public decimal Salary{get;set;}
    public Department? Department;

}
