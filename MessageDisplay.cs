// Name: Kendrick Antwi
// Date: December 12, 2026
// Assignment: SDC320 Final Project
// Description: Helper for printing a banner, welcome text and a course. Not used by the final menu.

namespace StudentAssignmentTracker;

public static class MessageDisplay
{
    public static void ShowBanner(string week, string title, string author)
    {
        Console.WriteLine($"{week} | {title}");
        Console.WriteLine($"By: {author}");
    }

    public static void ShowWelcome()
    {
        Console.WriteLine();
        Console.WriteLine("Welcome to the Student Assignment Tracker!");
        Console.WriteLine("Track your courses, quizzes and exams in one place.");
        Console.WriteLine("\"Procrastination is the art of keeping up with yesterday.\" - Don Marquis");
        Console.WriteLine();
    }

    public static void ShowCourse(Course course)
    {
        Console.WriteLine($"{course.Code} - {course.Name} (Instructor: {course.Instructor}, {course.Credits} credits)");
        foreach (Assignment a in course.Assignments)
        {
            // Polymorphism: each assignment prints its own details.
            Console.WriteLine(a.GetSummary());
        }
        Console.WriteLine($"Graded so far: {course.TotalEarned()}/{course.TotalPossibleGraded()} points = {course.CurrentPercent():F1}%");
        Console.WriteLine();
    }
}
