using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_Management_System
{
     class CommissionEmployee : Employee 
    {
        public double Target {  get; set; }
         public double Rate { get; set; }

        public CommissionEmployee(string name, int employeeID, string phone, string email, string jobTitle, double target, double rate)
            :base(name , employeeID, phone, email, jobTitle)
        {
            Target = target;
            Rate = rate;
        }




        public override double CalculatePay()
        {
           return Rate * Target;
        }

        public override string DisplayDetails()
        {
            return $"Name: {Name}, Target: {Target},Rate {Rate}, EmployeeID: {EmployeeID}, Phone: {Phone}, Email: {Email}, JobTitle: {JobTitle}\n" +
                   $"Benefits:\n{DisplayEmployeeBenefits()}" +
                   $"Base Pay: {CalculatePay()}, Total Benefits: {GetTotalBenefits()}, Total Salary: {GetSalary()}";
        }


        public override double GetSalary()
        {
            return CalculatePay() + GetTotalBenefits();
        }

    }
}
