// Name: Kendrick Antwi
// Date: 2026-11-29
// Purpose: Represents an academic course composed of Assignment objects and calculates overall grades.

using System.Collections.Generic;
using System.Linq;

namespace StudentAssignmentTracker
{
    public class Course
    {
        // Public properties with get/set access specifiers for course metadata and composed assignments.
        public int CourseId { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public string Instructor { get; set; }
        public int Credits { get; set; }
        public List<Assignment> Assignments { get; set; }

        // Compatibility aliases used by display helpers.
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

        // Public Constructor: initializes required course attributes and instantiates the Assignments list.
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
            double totalObtained = Assignments.Sum(a => a.PointsObtained);
            double totalAvailable = Assignments.Sum(a => a.PointsAvailable);
            return $"{CourseCode} - {CourseName}: {totalObtained:0.##}/{totalAvailable:0.##} ({CalculateCoursePercentage():0.0}%)";
        }

        public override string ToString()
        {
            return $"{CourseCode}: {CourseName} (Instructor: {Instructor}, Credits: {Credits}) | " +
                   $"Current Grade: {CalculateCoursePercentage():0.0}% | Assignments: {Assignments.Count}";
        }
    }
}