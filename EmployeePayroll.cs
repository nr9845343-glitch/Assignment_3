using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3
{
    public sealed class EmployeePayroll
    {
        private double salary;
        private double tax;

        public EmployeePayroll(double salary, double tax)
        {
            this.salary = salary;
            this.tax = tax;
        }
        public double calculateSalary()
        {
            return salary;
        }
        public double calculateTax()
        {
            return tax;
        }
        public double calutateNetSalary()
        {
            return salary - tax;
        }
        public void displayPayroll()
        {
            Console.WriteLine("Salary :"+  calculateSalary());
            Console.WriteLine("Tax :" + calculateTax());
            Console.WriteLine("NetSalary :" +  calutateNetSalary());
        }
    }
}
