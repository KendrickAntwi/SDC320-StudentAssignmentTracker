// Name: Kendrick Antwi
// Date: 2026-11-30
// Purpose: Main console application for SDC320 Week 3 Project demonstrating abstraction,
//          multiple constructors, and access specifiers in the Student Assignment Tracker.

using System;
using System.Collections.Generic;

namespace StudentAssignmentTracker
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("=================================================================");
            Console.WriteLine("SDC320 Course Project - Week 3: Student Assignment Tracker");
            Console.WriteLine("Developed by: Kendrick Antwi");
            Console.WriteLine("=================================================================");
            Console.WriteLine("Welcome! This application tracks courses, quizzes, and exams using");
            Console.WriteLine("abstraction, overloaded constructors, and scoped access specifiers.\n");

            // Instantiate courses using both primary and overloaded constructors
            Course sdc320 = new Course(1, "SDC320", "Object-Oriented Programming", "Prof. Alexander", 4);
            Course cmsc135 = new Course(2, "CMSC135", "Network Security & Packet Analysis", "Prof. Mensah");

            // Instantiate concrete Quiz and Exam subclasses (Assignment itself is abstract)
            Assignment week2Quiz = new Quiz(101, sdc320.CourseId, "Interfaces & Polymorphism Quiz", DateTime.Now.AddDays(-5), 25, 10, 20, 23, true);
            Assignment week3Quiz = new Quiz(102, sdc320.CourseId, "Access Specifiers Quick Check", DateTime.Now.AddDays(2), 20, 8);
            Assignment midtermExam = new Exam(103, sdc320.CourseId, "OOP Architecture Midterm", DateTime.Now.AddDays(-1), 100, true, 30.0, 91, true);

            Assignment labQuiz = new Quiz(201, cmsc135.CourseId, "Wireshark Capture Quiz", DateTime.Now.AddDays(4), 30, 12);
            Assignment finalExam = new Exam(202, cmsc135.CourseId, "Penetration Testing Final", DateTime.Now.AddDays(14), 150, 40.0);

            // Demonstrate controlled state mutation via public method
            week3Quiz.RecordScore(19);

            sdc320.AddAssignment(week2Quiz);
            sdc320.AddAssignment(week3Quiz);
            sdc320.AddAssignment(midtermExam);

            cmsc135.AddAssignment(labQuiz);
            cmsc135.AddAssignment(finalExam);

            List<Course> courses = new List<Course> { sdc320, cmsc135 };

            foreach (Course course in courses)
            {
                Console.WriteLine(course.ToString());
                foreach (Assignment item in course.Assignments)
                {
                    Console.WriteLine("  -> " + item.ToString());
                }
                Console.WriteLine();
            }
        }
    }
}