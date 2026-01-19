using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB_First
{
    internal class Program
    {
       public  static void Main(string[] args)
        {
            using (var context = new CompanyDBEntities())
            {
                var employees = context.Employees.Select(e => new
                {
                    e.empname,
                    e.DeptName,
                    Department = e.Department.DeptName
                }).ToList();

                foreach(var employee in employees)
                {
                    Console.WriteLine($"{employee.empname} | {employee.DeptName}");
                }
            }

            Console.ReadLine();


        }
    }
}
