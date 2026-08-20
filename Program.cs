using Assignment_3;
using System;

class Program
{
    static void Main()
    {
        //Student Details
        double obtainedMarks = 450;
        double totalMarks = 500;

        int presentday = 85;
        int totalday = 100;

        
        double cpercentage = StudentUtility.cPercentage(
            obtainedMarks, totalMarks);

        string cgrade = StudentUtility.cGrade(cpercentage);

        double attendancePercentage = StudentUtility.attendencePercentage(
            presentday, totalday);

        Console.WriteLine("Percentage: " + cpercentage + "%");
        Console.WriteLine("Grade: " + cgrade);
        Console.WriteLine("Attendance: " + attendancePercentage + "%");

        //Account Details
        BankAccount account = new BankAccount("12584200049","Ashish",100000);
        account.displayaccount();
        account.Deposit(50000);
        account.Withdrawal(3000);

        //EmployeePayroll
        EmployeePayroll employee = new EmployeePayroll(45000, 4530);
        employee.displayPayroll();

        //SHAPE
        Circle circle = new Circle(5);
        Rectangle rectangle = new Rectangle(10, 5);
        Console.WriteLine("Area of Circle:" + circle.CalculateArea());
        Console.WriteLine("Area of Reactangle:" + rectangle.CalculateArea());

        //Vehicle 
        Vehicle vehicel = new Vehicle();
        vehicel.VehicleNumber = "Ak14122004";
        vehicel.VehicleName = "Tyago";
        vehicel.VehicleType = "Car";
        vehicel.DisplayVehicleDetails();
        vehicel.StartVehicle();

        //Question 7
        Repository<Student> studentRepository =
           new Repository<Student>();

        Student student1 = new Student
        {
            RollNumber = 101,
            Name = "Ashish"
        };

        Student student2 = new Student
        {
            RollNumber = 102,
            Name = "Rahul"
        };

        studentRepository.Add(student1);
        studentRepository.Add(student2);

        Console.WriteLine("Students:");

        foreach (Student student in studentRepository.GetAll())
        {
            student.Display();
        }

        Repository<Employee> employeeRepository =
            new Repository<Employee>();

        Employee employee1 = new Employee
        {
            EmployeeId = 201,
            Name = "Amit"
        };

        Employee employee2 = new Employee
        {
            EmployeeId = 202,
            Name = "Raj"
        };
        employeeRepository.Add(employee1);
        employeeRepository.Add(employee2);

        Console.WriteLine("\nEmployees:");

        foreach (Employee emp in employeeRepository.GetAll())
        {
            emp.Display();
        }

        //Question_8
        University.Department d= new University.Department();
        d.DepartmentName = "Computer Science";
        d.HODName = "Rohit Agrawal";
        d.NumberOfFaculty = 15;
        d.Display();

        //Question_9
        Console.WriteLine("Applicaton Configuration");
        AppConfiguration.Display();

        //Question_10
        EmailNotification email =
            new EmailNotification();

        email.SendNotification();

        ImportantEmailNotification importantEmail =
            new ImportantEmailNotification();

        importantEmail.SendNotification();
    }
}