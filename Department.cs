using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace HR_Management_System
{
    class Department
    {
        private int DeptID { get; set; }
        private string DepartmentName { get; set; }

        private List<Employee> Employees { get; set; }


        public Department(int DepartmentID, string DepartmentName)
        {
            this.DeptID = DepartmentID;
            this.DepartmentName = DepartmentName;
            Employees = new List<Employee>();
        }


        public void Print()
        {
            Console.WriteLine($"deparment name is {DepartmentName}\n" +
                              $"deparment ID : {DeptID} ");
        }


        public void AddEmployee(Employee employee)
        {
            Employees.Add(employee);
        }

        public void RemoveEmployeeById(int id)
        {
            Employee target = null;
            foreach (var emp in Employees)
            {
                if (emp.GetEmployeeID() == id)
                {
                    target = emp;
                    break;
                }
            }

            if (target != null)
            {
                Employees.Remove(target);
            }
            else
            {
                Console.WriteLine($"No employee found with ID: {id}");
            }
        }


        public void DisplayEmployees()
        {
            foreach (var emp in Employees)
            {
                Console.WriteLine(emp.DisplayDetails());
            }
        }

        public int GetEmployeeCount()
        {
            return Employees.Count;
        }

        public double GetAverageSalary()
        {
            if (Employees.Count == 0)
                return 0;

            double totalSalary = 0;
            foreach (var emp in Employees)
            {
                totalSalary += emp.GetSalary();
            }

            return totalSalary / Employees.Count;
        }



    }
}
