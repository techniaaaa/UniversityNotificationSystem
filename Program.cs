using System.Security.Cryptography.X509Certificates;

namespace UniversityNotificationSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //instantiating student and the OOP course, the student and course repositories

            var student1 = new Student();
            var student2 = new Student();
            var student3 = new Student();

            student1.Name = "Guga Rukhadze";
            student2.Name = "Anastasia Karabekovi";
            student3.Name = "John Doe";

            student1.Score = 100.0f;
            student2.Score = 99.0f;
            student3.Score = 67.0f;

            student1.IsActive = true;
            student2.IsActive = true;
            student3.IsActive = false;

            var StudentRepository = new GenericRepository<Student>();
            var CourseRepository = new GenericRepository<Course>();

            var OOP = new Course();
            OOP.CourseName = "Object Oriented Programming";

            StudentRepository.Add(student1);
            StudentRepository.Add(student2);
            StudentRepository.Add(student3);


            CourseRepository.Add(OOP);


            



            //subscribing

            OOP.AnouncementPosted += student1.ReceiveNotification;
            OOP.AnouncementPosted += student2.ReceiveNotification;
            OOP.AnouncementPosted += student3.ReceiveNotification;

            //here the OOP lector creates an announcement

            string announcement1 = "This is to inform you that the midterm exam is scheduled for 21 of April";
            //AnouncementPosted.Invoke();
            OOP.MakeAnouncement(announcement1);

            int countOfAnouncement = OOP.count;

            //lambda function showcase

            var SortedStudentRepository = StudentRepository.GetAll().Where(n => n.Score > 80);
            Console.WriteLine("Students with high score:");
            foreach (var student in SortedStudentRepository)
            {
                Console.WriteLine(student.Name);
            }

            var IsGuga = StudentRepository.GetAll().Exists(n => n.Name.Contains("Guga ") );
            if (IsGuga)
            {
                Console.WriteLine("There exist students with name 'Guga'");
            }
            else { Console.WriteLine("There dont exist students with name 'Guga'"); }

            // out using showcase

            static bool TryCreateStudent(string nameInput, string scoreInput, out Student student)
            {
                student = null;

                if (!float.TryParse(scoreInput, out float score))
                    return false;

                student = new Student
                {
                    Name = nameInput,
                    Score = score,
                    IsActive = true
                };

                return true;
            }
            Console.WriteLine(TryCreateStudent("Test Student", "67,67", out Student testStudent));
            Console.WriteLine(testStudent.Name + " " + testStudent.Score.ToString());




        }
    }
}
