using System;
using System.Collections.Generic;

namespace task_da6
{
    internal class School
    {
        public List<Student> Students;
        public List<Course> Courses;

        public School()
        {
            Students = new List<Student>();
            Courses = new List<Course>();
        }

        // Add a student
        public void AddStudent(Student student)
        {
            foreach (var s in Students)
            {
                if (s.id == student.id)
                {
                    Console.WriteLine("Error: Student ID must be unique!");
                    return;
                }
            }
            Students.Add(student);
            Console.WriteLine($"Student {student.name} added successfully.");
        }

        // Add a course
        public void AddCourse(Course course)
        {
            Courses.Add(course);
            Console.WriteLine($"Course {course.Name} added successfully.");
        }

        // Enroll student in a course
        public void EnrollStudentInCourse(int studentID, string courseName)
        {
            Student student = Students.Find(s => s.id == studentID);
            if (student == null)
            {
                Console.WriteLine($"Student with ID {studentID} not found.");
                return;
            }

            Course course = Courses.Find(c => c.Name == courseName);
            if (course == null)
            {
                Console.WriteLine($"Course {courseName} not found.");
                return;
            }

            student.EnrollCourse(courseName);
            Console.WriteLine($"{student.name} has been enrolled in {courseName}.");
        }

        // Display all students
        public void DisplayAllStudents()
        {
            Console.WriteLine("\n=== All Students ===");
            foreach (var student in Students)
            {
                student.DisplayDetails();
            }
        }

        // Display all courses
        public void DisplayAllCourses()
        {
            Console.WriteLine("\n=== All Courses ===");
            foreach (var course in Courses)
            {
                course.DisplayDetails();
            }
        }

        // Indexer to access student by ID
        public Student this[int studentID]
        {
            get { return Students.Find(s => s.id == studentID); }
        }
    }
}
