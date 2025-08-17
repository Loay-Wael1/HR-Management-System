using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_Management_System
{
    class ManagerEmployee : SalariedEmployee
    {
        private double Bouns;

        public ManagerEmployee(string name, double salary, int employeeID, string phone, string email, string jobTitle, double bouns)
            : base(name, salary, employeeID, phone, email, jobTitle)
        {
            Bouns = bouns;
        }

        public override double CalculatePay()
        {
            return Salary + Bouns;
        }

        public override double GetSalary()
        {
            return CalculatePay() + GetTotalBenefits();
        }

        public override string DisplayDetails()
        {
            return $"Name: {Name}, Salary: {Salary}, Bonus: {Bouns}, EmployeeID: {EmployeeID}, Phone: {Phone}, Email: {Email}, JobTitle: {JobTitle}\n" +
                   $"Benefits:\n{DisplayEmployeeBenefits()}" +
                   $"Base Pay: {CalculatePay()}, Total Benefits: {GetTotalBenefits()}, Total Salary: {GetSalary()}";
        }

        public void AddBouns(double Morebouns)
        {
            Bouns += Morebouns;
        }
    }

}
