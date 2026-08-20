using System;

namespace Assignment_3
{
    public partial class Vehicle
    {
        public void DisplayVehicleDetails()
        {
            Console.WriteLine("Vehicle Number: " + VehicleNumber);
            Console.WriteLine("Vehicle Name: " + VehicleName);
            Console.WriteLine("Vehicle Type: " + VehicleType);
        }

        public void StartVehicle()
        {
            Console.WriteLine("Vehicle started.");
        }
    }
}