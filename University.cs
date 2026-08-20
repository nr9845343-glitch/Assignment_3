using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3
{
    public class University
    {
        public class Department
        {
            public string DepartmentName { get; set; }
            public string HODName { get; set; }
            public int NumberOfFaculty { get; set; }
            public void Display()
            {
                Console.WriteLine("Department Name:"+ DepartmentName);
                Console.WriteLine("HOD Name:"+ HODName);
                Console.WriteLine("Number of Faculy:" +NumberOfFaculty);
            }
        }
        
    }
}
