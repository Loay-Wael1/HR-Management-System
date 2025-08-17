using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_Management_System
{
    class SalariedEmployee : Employee
    {
        public double Salary { get; set; }

        public SalariedEmployee(string name, double salary, int employeeID, string phone, string email, string jobTitle)
            : base(name, employeeID, phone, email, jobTitle)
        {
            this.Salary = salary;
        }

        public override string DisplayDetails()
        {
            return $"Name: {Name}, Salary: {Salary}, EmployeeID: {EmployeeID}, Phone: {Phone}, Email: {Email}, JobTitle: {JobTitle}\n" +
                   $"Benefits:\n{DisplayEmployeeBenefits()}" +
                   $"Base Pay: {CalculatePay()}, Total Benefits: {GetTotalBenefits()}, Total Salary: {GetSalary()}";
        }

        public override double CalculatePay()
        {
            return Salary;
        }

        public override double GetSalary()
        {
            return CalculatePay() + GetTotalBenefits();
        }
    }
}
