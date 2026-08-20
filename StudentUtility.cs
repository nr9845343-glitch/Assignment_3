using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3
{
    internal class StudentUtility
    {
        public static double cPercentage(double obtainMarks, double totalMarks)
        {
            return (obtainMarks / totalMarks) * 100;
        }
        public static string cGrade(double percentage)
        {
            if (percentage >= 90)
            {
                return "A+";
            }
            else if (percentage >= 80)
            {
                return "A";
            }
            else if (percentage >= 70)
            {
                return "B";
            }
            else if (percentage >= 60)
            {
                return "c";
            }
            else if (percentage >= 50)
            {
                return "D";
            }
            else
            {
                return "Fail";
            }

        }
        public static double attendencePercentage(int presentday, int totalday)
        {
            return ((double)presentday / totalday) * 100;
        }
    }
}
