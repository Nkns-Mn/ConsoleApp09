using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee employee = new Employee();
            employee.EmployeeId = "E002";
            employee.Name = "田中花子";
            Console.WriteLine("社員ID:"+ employee.EmployeeId+", " +"名前:"+ employee.Name);

        }
    }
    class Employee
    {
        public string EmployeeId { get; set; }
        public string Name { get; set; }
    }
}
