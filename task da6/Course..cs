using System;

namespace task_da6
{
    internal class Course
    {
        public string Name;
        public string Instructor;

        public Course(string name, string instructor)
        {
            Name = name;
            Instructor = instructor;
        }

        // Display course details
        public void DisplayDetails()
        {
            Console.WriteLine($"Course Name: {Name}, Instructor: {Instructor}");
        }
    }
}
