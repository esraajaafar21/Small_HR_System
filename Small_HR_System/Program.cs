using Microsoft.EntityFrameworkCore;
using System.Linq;
namespace Small_HR_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var Context = new AppDbContest();
            var departments = Context.Departments .Include (x => x.Employees.Where(w=>w.IsActive)).ToList();
            foreach (var department in departments)
            {
                Console.WriteLine(department.Name);
                foreach (var employee in department.Employees)
                {
                    Console.WriteLine (employee.Name);
                }
            }
            var employeeSummaries = Context.Employees.AsNoTracking().Select(e => new
            {
                e.ID,
                e.Name,
                DepartmentName=e.Department.Name

            }).ToList();
            var Employee = Context.Employees.Find(1);
                Employee.Salary = 2500;
            Context.SaveChanges();
        }
    }
}
