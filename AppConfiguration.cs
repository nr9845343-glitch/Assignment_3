using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3
{
    public sealed class AppConfiguration
    {
        private AppConfiguration() { }
        public static string ConnectionString = "Server=localhost;Database=StudentDB;Trusted_Connection=True;";
        public static string ApplicationName = "Student Management System";
        public static string ApplicationVersion = "1.0";
        public static void Display()
        {
            System.Console.WriteLine("Application Name:" + ApplicationName);
            System.Console.WriteLine("Application Version:"+ ApplicationVersion );
            System.Console.WriteLine("Connection String:"+ ConnectionString);
        }
    }
}
