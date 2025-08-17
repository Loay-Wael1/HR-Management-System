using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace HR_Management_System
{
    abstract class Employee
    {
        protected string Name { get; set; }
        protected int EmployeeID { get; set; }
        protected string Phone { get; set; }
        protected string Email { get; set; }
        protected string JobTitle { get; set; }

        protected List<Benefit> Benefits { get; set; }
        public void SetPhone(string phone)
        {
            this.Phone = phone;
        }

        public void SetJobTitle(string jobTitle)
        {
            this.JobTitle = jobTitle;
        }


        public Employee(string name, int employeeID, string phone, string email, string jobTitle)
        {
            Name = name;
            EmployeeID = employeeID;
            Phone = phone;
            Email = email;
            JobTitle = jobTitle;
            Benefits = new List<Benefit>();
        }

        public void AddBenefit(Benefit benefit)
        {
            Benefits.Add(benefit);
        }

        public double GetTotalBenefits()
        {
            double total = 0;
            foreach (var benefit in Benefits)
            {
                total += benefit.CalculateBenefit();
            }
            return total;
        }

        public string DisplayEmployeeBenefits()
        {
            string result = "";
            foreach (var benefit in Benefits)
            {
                result += benefit.DisplayBenefit() + "\n";
            }
            return result;
        }
        public int GetEmployeeID()
        {
            return EmployeeID;
        }
        public abstract string DisplayDetails();
        public abstract double GetSalary();
        public abstract double CalculatePay();
    }
}
