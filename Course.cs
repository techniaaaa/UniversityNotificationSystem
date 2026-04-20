using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityNotificationSystem
{
    public delegate void AnouncementHandler(string message);
    internal class Course
    {
        public int count { get; private set; }


        public string? CourseName { get; set; }
        public event AnouncementHandler? AnouncementPosted;
        public void MakeAnouncement(string message)
        {
            Console.WriteLine($"New anouncement in {CourseName}!!");
            count++;
            AnouncementPosted?.Invoke(message);
        }
        public Course()
        {
            
        }

    }
}
