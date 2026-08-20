using System;

namespace Assignment_3
{
    // Abstract parent class
    public abstract class Notification
    {
        // Abstract method
        public abstract void SendNotification();
    }

    // Child class
    public class EmailNotification : Notification
    {
        // Implementing abstract method
        public override void SendNotification()
        {
            Console.WriteLine("Email notification sent.");
        }
    }

    // Sealed child class
    public sealed class ImportantEmailNotification : EmailNotification
    {
        // Overriding SendNotification
        public override void SendNotification()
        {
            Console.WriteLine("Important email notification sent.");
        }
    }
}