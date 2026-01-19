using Domain.Models;

namespace Infrastructure.Services;

public class DepartamentService
{
    List<Department> departments = new List<Department>();

    public List<Department> GetDepartament()
    {
        return departments;
    }

    public void AddDepartament(Department departament)
    {
        departments.Add( departament);
            
    }

    public int CountDepartament()
    {
        return departments.Count;
    }
}
