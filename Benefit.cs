using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_Management_System
{
    abstract class Benefit
    {
        protected string PlanType { get; set; }
        protected double Amount { get; set; }

        public Benefit(string planType, double amount)
        {
            PlanType = planType;
            Amount = amount;
        }

        public abstract double CalculateBenefit();
        public abstract string DisplayBenefit();
    }
}
