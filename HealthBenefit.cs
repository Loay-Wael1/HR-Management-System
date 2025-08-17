using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_Management_System
{
    class HealthBenefit : Benefit
    {
        private string Info { get; set; }
        private string Coverage { get; set; }

        public HealthBenefit(string info, string coverage, string planType, double amount)
            : base(planType, amount)
        {
            Info = info;
            Coverage = coverage;
        }

        public override double CalculateBenefit()
        {
            return Amount * 0.20;
        }

        public override string DisplayBenefit()
        {
            return $"Plan Type: {PlanType}, Amount: {Amount}, Coverage: {Coverage}, Info: {Info}";
        }
    }
}
