// Name: Kendrick Antwi
// Date: 2026-11-29
// Assignment: SDC320 Course Project - Class Implementation (Phase #1)
// Description: Console application providing interactive course/assignment management,
//              upcoming 7-day deadline filtering, and polymorphic assignment output.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace StudentAssignmentTracker
{
    internal class Program
    {
        private static readonly List<Course> Courses = new List<Course>();
        private static int _nextCourseId = 1;
        private static int _nextAssignmentId = 1;

        private static void Main(string[] args)
        {
            SeedSampleData();

            bool running = true;
            while (running)
            {
                PrintMenu();
                Console.Write("Select an option: ");
                string choice = (Console.ReadLine() ?? string.Empty).Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ViewCourses();
                        break;
                    case "2":
                        ViewAssignmentsForCourse();
                        break;
                    case "3":
                        ViewUpcomingDeadlines();
                        break;
                    case "4":
                        ViewGradeSummaries();
                        break;
                    case "5":
                        AddCourse();
                        break;
                    case "6":
                        AddAssignment();
                        break;
                    case "7":
                        MarkAssignmentCompleted();
                        break;
                    case "8":
                        DeleteAssignment();
                        break;
                    case "9":
                        running = false;
                        Console.WriteLine("Exiting Student Assignment Tracker. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid selection. Please choose a number from 1 to 9.");
                        break;
                }

                Console.WriteLine();
            }
        }

        private static void PrintMenu()
        {
            Console.WriteLine("=== Student Assignment Tracker (Phase #1) ===");
            Console.WriteLine("1. View Enrolled Courses");
            Console.WriteLine("2. View Assignments for a Course");
            Console.WriteLine("3. View Assignments Due in Next 7 Days");
            Console.WriteLine("4. View Course Grade Summaries");
            Console.WriteLine("5. Add a New Course");
            Console.WriteLine("6. Add an Assignment (Quiz or Exam)");
            Console.WriteLine("7. Mark Assignment Completed / Update Score");
            Console.WriteLine("8. Delete an Assignment");
            Console.WriteLine("9. Exit");
        }

        private static void PrintAssignmentDetails(Assignment assignment)
        {
            Console.WriteLine($"  - ID {assignment.AssignmentId}: {assignment.ToString()}");
        }

        private static void ViewCourses()
        {
            if (Courses.Count == 0)
            {
                Console.WriteLine("No courses found.");
                return;
            }

            Console.WriteLine("Enrolled Courses:");
            foreach (Course course in Courses)
            {
                Console.WriteLine($"  ID {course.CourseId}: {course.ToString()}");
            }
        }

        private static void ViewAssignmentsForCourse()
        {
            Course course = PromptForCourse();
            if (course == null)
            {
                return;
            }

            Console.WriteLine($"Assignments for {course.CourseCode} - {course.CourseName}:");
            if (course.Assignments.Count == 0)
            {
                Console.WriteLine("  No assignments recorded for this course.");
                return;
            }

            foreach (Assignment assignment in course.Assignments.OrderBy(a => a.DueDate))
            {
                PrintAssignmentDetails(assignment);
            }
        }

        private static void ViewUpcomingDeadlines()
        {
            DateTime today = DateTime.Today;
            DateTime cutoff = today.AddDays(7);

            var upcoming = Courses
                .SelectMany(c => c.Assignments.Select(a => new { Course = c, Assignment = a }))
                .Where(x => x.Assignment.DueDate.Date >= today && x.Assignment.DueDate.Date <= cutoff)
                .OrderBy(x => x.Assignment.DueDate)
                .ToList();

            Console.WriteLine($"Assignments Due Between {today:yyyy-MM-dd} and {cutoff:yyyy-MM-dd}:");
            if (upcoming.Count == 0)
            {
                Console.WriteLine("  No deadlines in the next 7 days.");
                return;
            }

            foreach (var item in upcoming)
            {
                Console.Write($"  [{item.Course.CourseCode}] ");
                PrintAssignmentDetails(item.Assignment);
            }
        }

        private static void ViewGradeSummaries()
        {
            if (Courses.Count == 0)
            {
                Console.WriteLine("No courses available.");
                return;
            }

            Console.WriteLine("Course Grade Summaries:");
            foreach (Course course in Courses)
            {
                Console.WriteLine($"  {course.GetCourseGradeSummary()}");
            }
        }

        private static void AddCourse()
        {
            Console.Write("Course Code (e.g., SDC320): ");
            string code = (Console.ReadLine() ?? string.Empty).Trim();
            Console.Write("Course Name: ");
            string name = (Console.ReadLine() ?? string.Empty).Trim();
            Console.Write("Instructor: ");
            string instructor = (Console.ReadLine() ?? string.Empty).Trim();
            Console.Write("Credits: ");
            if (!int.TryParse(Console.ReadLine(), out int credits) || credits <= 0)
            {
                Console.WriteLine("Validation error: Credits must be a positive whole number.");
                return;
            }

            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(instructor))
            {
                Console.WriteLine("Validation error: Course code, name, and instructor are required.");
                return;
            }

            Course course = new Course(_nextCourseId++, code, name, instructor, credits);
            Courses.Add(course);
            Console.WriteLine($"Course '{course.CourseCode} - {course.CourseName}' added successfully.");
        }

        private static void AddAssignment()
        {
            Course course = PromptForCourse();
            if (course == null)
            {
                return;
            }

            Console.Write("Type (1 for Quiz, 2 for Exam): ");
            string typeChoice = (Console.ReadLine() ?? string.Empty).Trim();
            if (typeChoice != "1" && typeChoice != "2")
            {
                Console.WriteLine("Validation error: Select 1 for Quiz or 2 for Exam.");
                return;
            }

            Console.Write("Title: ");
            string title = (Console.ReadLine() ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Validation error: Title cannot be empty.");
                return;
            }

            Console.Write("Due Date (yyyy-MM-dd): ");
            if (!DateTime.TryParseExact(
                (Console.ReadLine() ?? string.Empty).Trim(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime dueDate))
            {
                Console.WriteLine("Validation error: Invalid date format. Use yyyy-MM-dd.");
                return;
            }

            Console.Write("Points Available: ");
            if (!double.TryParse(Console.ReadLine(), out double pointsAvailable) || pointsAvailable <= 0)
            {
                Console.WriteLine("Validation error: Points available must be greater than 0.");
                return;
            }

            Assignment created;
            if (typeChoice == "1")
            {
                Console.Write("Number of Questions: ");
                if (!int.TryParse(Console.ReadLine(), out int questionCount) || questionCount <= 0)
                {
                    Console.WriteLine("Validation error: Question count must be a positive integer.");
                    return;
                }

                created = new Quiz(_nextAssignmentId++, course.CourseId, title, dueDate, pointsAvailable, questionCount);
            }
            else
            {
                Console.Write("Topics Covered: ");
                string topics = (Console.ReadLine() ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(topics))
                {
                    Console.WriteLine("Validation error: Topics covered cannot be empty.");
                    return;
                }

                created = new Exam(_nextAssignmentId++, course.CourseId, title, dueDate, pointsAvailable, topics);
            }

            course.AddAssignment(created);
            Console.WriteLine($"Added {created.GetAssignmentType()} '{created.Title}' to {course.CourseCode}.");
        }

        private static void MarkAssignmentCompleted()
        {
            Course course = PromptForCourse();
            if (course == null)
            {
                return;
            }

            Console.Write("Assignment ID: ");
            if (!int.TryParse(Console.ReadLine(), out int assignmentId))
            {
                Console.WriteLine("Validation error: Invalid Assignment ID.");
                return;
            }

            Assignment assignment = course.Assignments.FirstOrDefault(a => a.AssignmentId == assignmentId);
            if (assignment == null)
            {
                Console.WriteLine("Assignment not found in this course.");
                return;
            }

            Console.Write($"Points Obtained (0 to {assignment.PointsAvailable}): ");
            if (!double.TryParse(Console.ReadLine(), out double obtained) || obtained < 0 || obtained > assignment.PointsAvailable)
            {
                Console.WriteLine($"Validation error: Points obtained must be between 0 and {assignment.PointsAvailable}.");
                return;
            }

            assignment.MarkCompleted(obtained);
            Console.WriteLine($"Updated '{assignment.Title}' -> {assignment.GetGradeSummary()} (Completed).");
        }

        private static void DeleteAssignment()
        {
            Course course = PromptForCourse();
            if (course == null)
            {
                return;
            }

            Console.Write("Assignment ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int assignmentId))
            {
                Console.WriteLine("Validation error: Invalid Assignment ID.");
                return;
            }

            Assignment assignment = course.Assignments.FirstOrDefault(a => a.AssignmentId == assignmentId);
            if (assignment == null)
            {
                Console.WriteLine("Assignment not found in this course.");
                return;
            }

            course.Assignments.Remove(assignment);
            Console.WriteLine($"Deleted assignment '{assignment.Title}'.");
        }

        private static Course PromptForCourse()
        {
            if (Courses.Count == 0)
            {
                Console.WriteLine("No courses available.");
                return null;
            }

            ViewCourses();
            Console.Write("Enter Course ID: ");
            if (!int.TryParse(Console.ReadLine(), out int courseId))
            {
                Console.WriteLine("Validation error: Invalid Course ID.");
                return null;
            }

            Course course = Courses.FirstOrDefault(c => c.CourseId == courseId);
            if (course == null)
            {
                Console.WriteLine("Course not found.");
            }

            return course;
        }

        private static void SeedSampleData()
        {
            Course sdc320 = new Course(_nextCourseId++, "SDC320", "Object-Oriented Programming", "Dr. Mensah", 3);
            sdc320.AddAssignment(new Quiz(_nextAssignmentId++, sdc320.CourseId, "OOP Concepts Quiz", DateTime.Today.AddDays(3), 20, 10, 18, true));
            sdc320.AddAssignment(new Exam(_nextAssignmentId++, sdc320.CourseId, "Midterm Exam", DateTime.Today.AddDays(6), 100, "Abstraction, Inheritance, Polymorphism", 0, false));

            Course cmsc135 = new Course(_nextCourseId++, "CMSC135", "Computer Networking", "Prof. Boateng", 3);
            cmsc135.AddAssignment(new Quiz(_nextAssignmentId++, cmsc135.CourseId, "TCP/IP & DNS Quiz", DateTime.Today.AddDays(2), 25, 12, 22, true));

            Courses.Add(sdc320);
            Courses.Add(cmsc135);
        }
    }
}