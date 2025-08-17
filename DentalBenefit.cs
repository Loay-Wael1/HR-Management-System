using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_Management_System
{
    class DentalBenefit : Benefit
    {
        public string Info { get; set; }

        public DentalBenefit(double amount, string planType, string info)
            : base(planType, amount)
        {
            Info = info;
        }

        public override double CalculateBenefit()
        {
            return Amount * 0.10;
        }


        public override string DisplayBenefit()

        {
        
            return $"Plan Type: {PlanType}, Amount: {Amount}, Info: {Info}";
        }
    }
}
