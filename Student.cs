using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3
{
    public class Student
    {
        public int RollNumber {  get; set; }    
        public string Name { get; set; }    
        public void Display()
        {
            Console.WriteLine("Roll Number :" + RollNumber +", Name:" + Name);
        }
    }
}
