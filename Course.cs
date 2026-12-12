// Name: Kendrick Antwi
// Date: December 12, 2026
// Assignment: SDC320 Final Project
// Description: A course and the assignments inside it. Also works out the course grade.

using System.Collections.Generic;
using System.Linq;

namespace StudentAssignmentTracker
{
    public class Course
    {
        // Access specifiers: public properties for the course info.
        public int CourseId { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public string Instructor { get; set; }
        public int Credits { get; set; }

        // Composition: a Course owns a list of its Assignments.
        public List<Assignment> Assignments { get; set; }

        // Shorter names used by MessageDisplay.
        public string Code
        {
            get => CourseCode;
            set => CourseCode = value;
        }

        public string Name
        {
            get => CourseName;
            set => CourseName = value;
        }

        // Constructor: sets the course info and starts an empty assignment list.
        public Course(int courseId, string courseCode, string courseName, string instructor, int credits)
        {
            CourseId = courseId;
            CourseCode = courseCode;
            CourseName = courseName;
            Instructor = instructor;
            Credits = credits;
            Assignments = new List<Assignment>();
        }

        public void AddAssignment(Assignment assignment)
        {
            if (assignment != null)
            {
                assignment.CourseId = CourseId;
                Assignments.Add(assignment);
            }
        }

        public double TotalEarned()
        {
            return Assignments.Sum(a => a.PointsObtained);
        }

        // Only finished assignments count toward the grade so far.
        public double TotalPossibleGraded()
        {
            return Assignments
                .Where(a => a.IsCompleted)
                .Sum(a => a.PointsAvailable);
        }

        public double CurrentPercent()
        {
            double possible = TotalPossibleGraded();
            if (possible <= 0)
            {
                return 0.0;
            }

            return (TotalEarned() / possible) * 100.0;
        }

        public double CalculateCoursePercentage()
        {
            double totalAvailable = Assignments.Sum(a => a.PointsAvailable);
            if (totalAvailable <= 0)
            {
                return 0.0;
            }

            double totalObtained = Assignments.Sum(a => a.PointsObtained);
            return (totalObtained / totalAvailable) * 100.0;
        }

        public string GetCourseGradeSummary()
        {
            return $"{CourseCode} - {CourseName}: {TotalEarned():0.##}/{TotalPossibleGraded():0.##} ({CurrentPercent():0.0}%)";
        }

        public override string ToString()
        {
            return $"{CourseCode}: {CourseName} (Instructor: {Instructor}, Credits: {Credits}) | " +
                   $"Current Grade: {CurrentPercent():0.0}% | Assignments: {Assignments.Count}";
        }
    }
}
