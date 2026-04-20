using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityNotificationSystem
{
    internal class Student
    {
        public string Name { get; set; }
        public float Score { get; set; }
        public bool IsActive { get; set; }
        public void ReceiveNotification(string message)
        {
            Console.WriteLine($"{Name}, you've got a new message on argus: {message}");
        }
    }
}
