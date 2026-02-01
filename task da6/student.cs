using System;
using System.Collections.Generic;
using System.Text;

namespace task_da6
{


    internal class Student
    {
   
        public string name;
        public int id;
        public List<string> courses; 

     
        public Student(string name, int id)
        {
            this.name = name;     
            this.id = id;          
            courses = new List<string>();
        }
        public Student(Student other)
        {
            this.name = other.name;
            this.id = other.id;
            courses = new List<string>(); 
        }
        public void EnrollCourse(string courseName)
        {
            if (!courses.Contains(courseName))
            {
                courses.Add(courseName);
            }
        }
        public void DisplayDetails()
        {
            Console.WriteLine($"Name: {name}, ID: {id}");
            Console.WriteLine("Courses:");
            if (courses.Count == 0)
            {
                Console.WriteLine("  No courses enrolled.");
            }
            else
            {
                foreach (var c in courses)
                {
                    Console.WriteLine($"  - {c}");
                }
            }
        }
    }

}
