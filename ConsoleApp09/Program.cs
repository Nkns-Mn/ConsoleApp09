using System;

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
