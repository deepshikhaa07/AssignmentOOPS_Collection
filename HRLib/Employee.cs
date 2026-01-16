using System;
using System.Net.Sockets;
using System.Transactions;

namespace HRLib
{
    public abstract class Employee
    {
        private double empNo;
        private string name;
        private string address;
        private static int count = 100;
        public double EmpNo
        {
            get { return empNo; }
            private set { empNo = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Address
        {
            get { return address; }
            set { address = value; }
        }

        public Employee()
        {
            count++;
            this.empNo = count;
            name = "Deepshikha Singh";
            address = "Nagpur";
        }

        public Employee( string name, string address) : this()
        {
            
            this.name = name;
            this.address = address;
        sbyte}

        public abstract double CalculateSalary();

        public override string ToString()
        {
            return $"EmpNo: {empNo}\nName: {name}\nAddress: {address}\n";
        }

    }

}
