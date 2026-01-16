using System;
using System.Collections.Generic;
using System.Text;

namespace HRLib
{
    public class ConfirmEmployee : Employee
    {

        private double basic;
        private string designation;
        public double Basic
        {
            get { return basic; }
            set {
                if (value < 5000)
                    throw new Exception();
                basic = value; }
        }
        public string Designation
        {
            get { return designation; }
            set { designation = value; }
        }

        public override string ToString()
        {
            return base.ToString() + $"Basic: {basic}\nDesignation:{designation}";
            
        }

        public ConfirmEmployee() : base()
        {
            basic = 1.0;
            designation = "Intern";
        }

        public ConfirmEmployee(string name, string address, double basic, string designation) : base(name, address)
        {
            this.Basic = basic;
            this.Designation = designation;
        }

        public sealed override double CalculateSalary()
        {
            double Hra, Conv, Pf, NetSalary;

            if (basic >= 30000)
            {
                Hra = basic * 0.30;
                Conv = basic * 0.30;
                Pf = basic * 0.10;
            }
            else if (basic >= 20000)
            {
                Hra = basic * 0.20;
                Conv = basic * 0.20;
                Pf = basic * 0.10;
            }
            else
            {
                Hra = basic * 0.10;
                Conv = basic * 0.10;
                Pf = basic * 0.10;
            }
            return NetSalary = basic + Hra + Conv - Pf;
        }
        static void Main(String[] args)
        {
            ConfirmEmployee example = new ConfirmEmployee();
            example.CalculateSalary();
        }
    }

}
