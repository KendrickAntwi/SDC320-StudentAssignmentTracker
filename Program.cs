// Name: Kendrick Antwi
// Date: December 12, 2026
// Assignment: SDC320 Final Project
// Description: Main program. Shows the menu, checks what the user types,
//              and calls the database to add, view, update and delete data.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace StudentAssignmentTracker
{
    internal class Program
    {
        // Access specifier: private, so only Program uses the database helper.
        private static readonly DatabaseHelper Db = new DatabaseHelper("assignment_tracker.db");

        // Dates are typed and shown like 12/31/2026.
        private const string DateFormat = "MM/dd/yyyy";

        private static void Main(string[] args)
        {
            PrintBanner();

            // Keeps running until the user types Q.
            bool running = true;
            while (running)
            {
                PrintMenu();
                Console.Write("Enter your choice: ");
                string choice = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ViewCourses(); break;
                    case "2": ViewAssignmentsForCourse(); break;
                    case "3": ViewUpcomingDeadlines(); break;
                    case "4": AddMenu(); break;
                    case "5": UpdateMenu(); break;
                    case "6": DeleteMenu(); break;
                    case "7": ViewGradeSummaries(); break;
                    case "Q":
                        running = false;
                        Console.WriteLine("Exiting Student Assignment Tracker. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Error: Invalid selection. Enter 1-7 or Q.");
                        break;
                }
                Console.WriteLine();
            }
        }

        private static void PrintBanner()
        {
            Console.WriteLine("Student Assignment Tracker");
            Console.WriteLine("By: Kendrick Antwi");
            Console.WriteLine();
            Console.WriteLine("Welcome to the Student Assignment Tracker!");
            Console.WriteLine("Track your courses, quizzes and exams in one place.");
            Console.WriteLine("\"Procrastination is the art of keeping up with yesterday.\" - Don Marquis");
            Console.WriteLine();
        }

        private static void PrintMenu()
        {
            Console.WriteLine("MAIN MENU");
            Console.WriteLine("1. View courses");
            Console.WriteLine("2. View assignments for a course");
            Console.WriteLine("3. View assignments due in the next 7 days");
            Console.WriteLine("4. Add a course or assignment");
            Console.WriteLine("5. Update a course or assignment");
            Console.WriteLine("6. Delete a course or assignment");
            Console.WriteLine("7. Grade summary");
            Console.WriteLine("Q. Quit");
        }

        private static void AddMenu()
        {
            Console.Write("Add: 1) Course  2) Assignment (Quiz/Exam): ");
            string c = (Console.ReadLine() ?? string.Empty).Trim();
            if (c == "1") AddCourse();
            else if (c == "2") AddAssignment();
            else Console.WriteLine("Error: Enter 1 or 2.");
        }

        private static void UpdateMenu()
        {
            Console.Write("Update: 1) Course  2) Assignment (due date, score, completed): ");
            string c = (Console.ReadLine() ?? string.Empty).Trim();
            if (c == "1") UpdateCourse();
            else if (c == "2") UpdateAssignment();
            else Console.WriteLine("Error: Enter 1 or 2.");
        }

        private static void DeleteMenu()
        {
            Console.Write("Delete: 1) Course  2) Assignment: ");
            string c = (Console.ReadLine() ?? string.Empty).Trim();
            if (c == "1") DeleteCourse();
            else if (c == "2") DeleteAssignment();
            else Console.WriteLine("Error: Enter 1 or 2.");
        }

        // Asks a Y/N question. Only "y" counts as yes.
        private static bool Confirm(string message)
        {
            Console.Write($"{message} (Y/N): ");
            return (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant() == "y";
        }

        // Polymorphism: Quiz and Exam override ToString, so each prints its own details here.
        private static void PrintAssignmentDetails(Assignment assignment)
        {
            Console.WriteLine($" - ID {assignment.AssignmentId}: {assignment.ToString()}");
        }

        private static void ViewCourses()
        {
            List<Course> courses = Db.GetAllCoursesWithAssignments();
            if (courses.Count == 0)
            {
                Console.WriteLine("No courses found in database.");
                return;
            }

            Console.WriteLine("Enrolled Courses:");
            foreach (Course course in courses)
            {
                Console.WriteLine($" ID {course.CourseId}: {course.ToString()}");
            }
        }

        private static void ViewAssignmentsForCourse()
        {
            Course? course = PromptForCourse();
            if (course == null) return;

            Console.WriteLine($"Assignments for {course.CourseCode} - {course.CourseName}:");
            if (course.Assignments.Count == 0)
            {
                Console.WriteLine(" No assignments recorded for this course.");
                return;
            }

            // Composition: the course holds its own assignments.
            foreach (Assignment assignment in course.Assignments)
            {
                PrintAssignmentDetails(assignment);
            }
        }

        private static void ViewUpcomingDeadlines()
        {
            List<Course> courses = Db.GetAllCoursesWithAssignments();
            DateTime today = DateTime.Today;
            DateTime cutoff = today.AddDays(7);

            // Get every unfinished assignment due in the next 7 days, soonest first.
            var upcoming = courses
                .SelectMany(c => c.Assignments.Select(a => new { Course = c, Assignment = a }))
                .Where(x => x.Assignment.DueDate.Date >= today && x.Assignment.DueDate.Date <= cutoff && !x.Assignment.IsCompleted)
                .OrderBy(x => x.Assignment.DueDate)
                .ToList();

            Console.WriteLine($"Assignments Due Between {today.ToString(DateFormat)} and {cutoff.ToString(DateFormat)}:");
            if (upcoming.Count == 0)
            {
                Console.WriteLine(" No deadlines in the next 7 days.");
                return;
            }

            foreach (var item in upcoming)
            {
                Console.Write($" [{item.Course.CourseCode}] ");
                PrintAssignmentDetails(item.Assignment);
            }
        }

        private static void ViewGradeSummaries()
        {
            List<Course> courses = Db.GetAllCoursesWithAssignments();
            if (courses.Count == 0)
            {
                Console.WriteLine("No courses available.");
                return;
            }

            Console.WriteLine("Course Grade Summaries:");
            foreach (Course course in courses)
            {
                Console.WriteLine($" {course.GetCourseGradeSummary()}");
            }
        }

        private static void AddCourse()
        {
            Console.Write("Course Code (example, SDC320): ");
            string code = (Console.ReadLine() ?? string.Empty).Trim();
            Console.Write("Course Name: ");
            string name = (Console.ReadLine() ?? string.Empty).Trim();
            Console.Write("Instructor: ");
            string instructor = (Console.ReadLine() ?? string.Empty).Trim();
            Console.Write("Credits: ");
            if (!int.TryParse(Console.ReadLine(), out int credits) || credits <= 0)
            {
                Console.WriteLine("Error: Credits must be a positive integer.");
                return;
            }

            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(instructor))
            {
                Console.WriteLine("Error: Course code, name, and instructor are required.");
                return;
            }

            // Constructor: id 0 because the database gives the real id.
            var course = new Course(0, code, name, instructor, credits);
            int newId = Db.AddCourse(course);
            Console.WriteLine($"Saved new course '{course.CourseCode} - {course.CourseName}' (ID: {newId}) to SQLite.");
        }

        private static void AddAssignment()
        {
            Course? course = PromptForCourse();
            if (course == null) return;

            Console.Write("Type 1 for Quiz, 2 for Exam: ");
            string typeChoice = (Console.ReadLine() ?? string.Empty).Trim();
            if (typeChoice != "1" && typeChoice != "2")
            {
                Console.WriteLine("Error: Select 1 for Quiz or 2 for Exam.");
                return;
            }

            Console.Write("Title: ");
            string title = (Console.ReadLine() ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Error: Title cannot be empty.");
                return;
            }

            Console.Write($"Due Date ({DateFormat}): ");
            if (!DateTime.TryParseExact((Console.ReadLine() ?? string.Empty).Trim(), DateFormat,
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dueDate))
            {
                Console.WriteLine($"Error: Invalid date format. Use {DateFormat}.");
                return;
            }

            Console.Write("Points Available: ");
            if (!double.TryParse(Console.ReadLine(), out double pointsAvailable) || pointsAvailable <= 0)
            {
                Console.WriteLine("Error: Points available must be greater than 0.");
                return;
            }

            // Inheritance and polymorphism: a Quiz or an Exam can both be held as an Assignment.
            Assignment created;
            if (typeChoice == "1")
            {
                Console.Write("Number of Questions: ");
                if (!int.TryParse(Console.ReadLine(), out int questionCount) || questionCount <= 0)
                {
                    Console.WriteLine("Error: Question count must be a positive integer.");
                    return;
                }
                created = new Quiz(0, course.CourseId, title, dueDate, pointsAvailable, questionCount);
            }
            else
            {
                Console.Write("Topics Covered: ");
                string topics = (Console.ReadLine() ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(topics))
                {
                    Console.WriteLine("Error: Topics covered cannot be empty.");
                    return;
                }
                created = new Exam(0, course.CourseId, title, dueDate, pointsAvailable, topics);
            }

            int newId = Db.AddAssignment(created);
            Console.WriteLine($"Assignment added: {created.Title} (due {created.DueDate.ToString(DateFormat)}). Saved as {created.GetAssignmentType()} (ID: {newId}).");
        }

        private static void UpdateCourse()
        {
            Course? course = PromptForCourse();
            if (course == null) return;

            // Pressing Enter keeps the old value.
            Console.Write($"New Course Code [{course.CourseCode}]: ");
            string codeInput = (Console.ReadLine() ?? string.Empty).Trim();
            string code = string.IsNullOrWhiteSpace(codeInput) ? course.CourseCode : codeInput;

            Console.Write($"New Course Name [{course.CourseName}]: ");
            string nameInput = (Console.ReadLine() ?? string.Empty).Trim();
            string name = string.IsNullOrWhiteSpace(nameInput) ? course.CourseName : nameInput;

            Console.Write($"New Instructor [{course.Instructor}]: ");
            string instructorInput = (Console.ReadLine() ?? string.Empty).Trim();
            string instructor = string.IsNullOrWhiteSpace(instructorInput) ? course.Instructor : instructorInput;

            Console.Write($"New Credits [{course.Credits}]: ");
            string creditsInput = (Console.ReadLine() ?? string.Empty).Trim();
            int credits = course.Credits;
            if (!string.IsNullOrWhiteSpace(creditsInput) && (!int.TryParse(creditsInput, out credits) || credits <= 0))
            {
                Console.WriteLine("Error: Credits must be a positive number.");
                return;
            }

            if (Db.UpdateCourse(course.CourseId, code, name, instructor, credits))
            {
                Console.WriteLine($"Course ID {course.CourseId} updated in SQLite.");
            }
        }

        private static void UpdateAssignment()
        {
            Course? course = PromptForCourse();
            if (course == null) return;

            if (course.Assignments.Count == 0)
            {
                Console.WriteLine("No assignments in this course to update.");
                return;
            }

            foreach (Assignment a in course.Assignments)
            {
                PrintAssignmentDetails(a);
            }

            Console.Write("Enter Assignment ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int assignmentId))
            {
                Console.WriteLine("Error: Invalid Assignment ID.");
                return;
            }

            Assignment? assignment = course.Assignments.FirstOrDefault(a => a.AssignmentId == assignmentId);
            if (assignment == null)
            {
                Console.WriteLine("Assignment not found in this course.");
                return;
            }

            Console.Write($"Points Obtained (0 to {assignment.PointsAvailable}) [{assignment.PointsObtained}]: ");
            string ptsInput = (Console.ReadLine() ?? string.Empty).Trim();
            double obtained = assignment.PointsObtained;
            if (!string.IsNullOrWhiteSpace(ptsInput))
            {
                if (!double.TryParse(ptsInput, out obtained) || obtained < 0 || obtained > assignment.PointsAvailable)
                {
                    Console.WriteLine($"Error: Points must be between 0 and {assignment.PointsAvailable}.");
                    return;
                }
            }

            Console.Write($"Mark as Completed? (y/n) [{(assignment.IsCompleted ? "y" : "n")}]: ");
            string compInput = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();
            bool isCompleted = string.IsNullOrWhiteSpace(compInput) ? assignment.IsCompleted : compInput == "y";

            Console.Write($"Due Date ({DateFormat}) [{assignment.DueDate.ToString(DateFormat)}]: ");
            string dateInput = (Console.ReadLine() ?? string.Empty).Trim();
            DateTime dueDate = assignment.DueDate;
            if (!string.IsNullOrWhiteSpace(dateInput) &&
                !DateTime.TryParseExact(dateInput, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out dueDate))
            {
                Console.WriteLine($"Error: Invalid date format. Use {DateFormat}.");
                return;
            }

            if (Db.UpdateAssignmentProgress(assignment.AssignmentId, obtained, isCompleted, dueDate))
            {
                Console.WriteLine($"Assignment '{assignment.Title}' updated in SQLite.");
            }
        }

        private static void DeleteAssignment()
        {
            Course? course = PromptForCourse();
            if (course == null) return;

            if (course.Assignments.Count == 0)
            {
                Console.WriteLine("No assignments in this course.");
                return;
            }

            foreach (Assignment a in course.Assignments)
            {
                PrintAssignmentDetails(a);
            }

            Console.Write("Enter Assignment ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int assignmentId))
            {
                Console.WriteLine("Error: Invalid Assignment ID.");
                return;
            }

            if (!course.Assignments.Any(a => a.AssignmentId == assignmentId))
            {
                Console.WriteLine("Assignment ID not found in this course.");
                return;
            }

            if (!Confirm($"Delete assignment ID {assignmentId}?"))
            {
                Console.WriteLine("Delete cancelled.");
                return;
            }

            if (Db.DeleteAssignment(assignmentId))
            {
                Console.WriteLine($"Deleted Assignment ID {assignmentId} from SQLite.");
            }
            else
            {
                Console.WriteLine("Assignment ID not found.");
            }
        }

        private static void DeleteCourse()
        {
            Course? course = PromptForCourse();
            if (course == null) return;

            if (!Confirm($"Delete course '{course.CourseCode}' and all of its assignments?"))
            {
                Console.WriteLine("Delete cancelled.");
                return;
            }

            if (Db.DeleteCourse(course.CourseId))
            {
                Console.WriteLine($"Deleted Course '{course.CourseCode}' and its associated assignments from SQLite.");
            }
        }

        // Shows the courses and returns the one the user picks, or null if the input is bad.
        private static Course? PromptForCourse()
        {
            List<Course> courses = Db.GetAllCoursesWithAssignments();
            if (courses.Count == 0)
            {
                Console.WriteLine("No courses available.");
                return null;
            }

            Console.WriteLine("Available Courses:");
            foreach (Course c in courses)
            {
                Console.WriteLine($" ID {c.CourseId}: {c.CourseCode} - {c.CourseName}");
            }

            Console.Write("Enter Course ID: ");
            if (!int.TryParse(Console.ReadLine(), out int courseId))
            {
                Console.WriteLine("Error: Invalid Course ID.");
                return null;
            }

            Course? selected = courses.FirstOrDefault(c => c.CourseId == courseId);
            if (selected == null)
            {
                Console.WriteLine("Course not found.");
            }
            return selected;
        }
    }
}
