using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_Management_System
{
     class HourlyEmployee : Employee
    {
        private double HoursWorked {  get; set; }
        private double Rate {  get; set; }


        public HourlyEmployee(string name, int employeeID, string phone, string email, string jobTitle , double hoursWorked, double rate )
            :base (name , employeeID , phone , email ,jobTitle)
        {
            HoursWorked = hoursWorked;
            Rate = rate;
        }

        public void addHours (int hours)
        {
            HoursWorked += hours;
        }

        public override double CalculatePay()
        {
            return Rate * HoursWorked;
        }

        public override string DisplayDetails()
        {
            return $"Name: {Name}, EmployeeID: {EmployeeID}, Phone: {Phone}, Email: {Email}, JobTitle: {JobTitle},HoursWorked{HoursWorked},Rate {Rate} \n" +
                   $"Benefits:\n{DisplayEmployeeBenefits()}" +
                   $"Base Pay: {CalculatePay()}, Total Benefits: {GetTotalBenefits()}, Total Salary: {GetSalary()}";
        }


        public override double GetSalary()
        {
            return CalculatePay() + GetTotalBenefits();
        }




    }
}
