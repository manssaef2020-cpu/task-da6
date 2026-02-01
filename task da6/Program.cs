using System;

namespace task_da6
{
    class Program
    {
        static void Main(string[] args)
        {
            School mySchool = new School();

            // Adding Courses
            mySchool.AddCourse(new Course("Mathematics", "Dr. Ali"));
            mySchool.AddCourse(new Course("Physics", "Dr. Mona"));
            mySchool.AddCourse(new Course("Computer Science", "Eng. Ahmed"));

            // Adding Students
            mySchool.AddStudent(new Student("Mohamed", 101));
            mySchool.AddStudent(new Student("Sara", 102));
            mySchool.AddStudent(new Student("Omar", 103));

            // Enroll students in courses
            mySchool.EnrollStudentInCourse(101, "Mathematics");
            mySchool.EnrollStudentInCourse(101, "Physics");
            mySchool.EnrollStudentInCourse(102, "Computer Science");
            mySchool.EnrollStudentInCourse(103, "Mathematics");

            // Using Copy Constructor
            Student copyStudent = new Student(mySchool[101]);
            Console.WriteLine("\n=== Copy Student (Empty Courses) ===");
            copyStudent.DisplayDetails();

            // Display all students
            mySchool.DisplayAllStudents();

            // Display all courses
            mySchool.DisplayAllCourses();

            // Example of indexing
            Console.WriteLine("\n=== Accessing student via indexer ===");
            Student indexedStudent = mySchool[102];
            if (indexedStudent != null)
            {
                indexedStudent.DisplayDetails();
            }

            Console.ReadLine();
        }
    }
}
