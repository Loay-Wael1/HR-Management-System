using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_Management_System
{
     class HR_System
    {
        private List<Employee> employees;
        public HR_System()
        {
            employees = new List<Employee>();
        }

        public void calcTotalPayroll()
        {
            double total = 0;
            foreach (Employee emp in employees)
            {
                total += emp.GetSalary();
            }
            Console.WriteLine($"Total payroll for all employees is: {total}");
        }

        public void addEmpolyee(Employee employee)
        {
            employees.Add(employee);

        }
        public void delEmpolyee(int id)
        {
            Employee Target = null;
            foreach (Employee e in employees) {

                if (e.GetEmployeeID() == id) { 
                
                    Target = e;
                }
            }
            if (Target != null) { 
            
                employees.Remove(Target);
            }
            else
            {
                Console.WriteLine( $"Cant find employee with id : {id}");
            }
        }
        public void editEmployee(int id, string newPhone, string newJobTitle)
        {
            bool found = false;
            foreach (Employee emp in employees)
            {
                if (emp.GetEmployeeID() == id)
                {
                    emp.SetPhone(newPhone);
                    emp.SetJobTitle(newJobTitle);
                    Console.WriteLine("Employee updated successfully.");
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Employee not found.");
            }
        }


        public void findEmployee(int id)
        {
            bool found = false;
            foreach (Employee emp in employees)
            {
                if (emp.GetEmployeeID() == id)
                {
                    Console.WriteLine(emp.DisplayDetails());
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine($"Employee with ID {id} not found.");
            }
        }


        public void ShowAll()
        {
            if (employees.Count == 0)
            {
                Console.WriteLine("No employees to display.");
            }
            else
            {
                foreach (Employee emp in employees)
                {
                    Console.WriteLine(emp.DisplayDetails());
                    Console.WriteLine("----------------------------------");
                }
            }
        }


    }
}
