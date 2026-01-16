using System;
using System.Collections.Generic;
using System.Text;

namespace HRLib
{
    public class Trainee : Employee
    {
        private int noOfDays;
        private double ratePerDay;
        public int NoOfDays
        {
            get { return noOfDays; }
            set { noOfDays = value; }
        }
        public double RatePerDay
        {
            get { return ratePerDay; }
            set { ratePerDay = value; }
        }

        public override string ToString()
        {
            return base.ToString() + $"No Of Days: {noOfDays}\nRate Per Day:{ratePerDay}";
            ;
        }

        public Trainee() : base()
        {
            noOfDays = 15;
            RatePerDay = 10;
        }

        public Trainee(string name, string address, double basic, string designation, int noOfDays, double ratePerDay) : base(name, address)
        {
            this.noOfDays = noOfDays;
            this.ratePerDay = ratePerDay;
        }
        public sealed override double CalculateSalary()
        {
            return noOfDays * ratePerDay;
        }
    }
}
