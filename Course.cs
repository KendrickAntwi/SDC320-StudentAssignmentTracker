// Name: Kendrick Antwi
// Date: 2026-11-29
// Assignment: SDC320 Course Project - Class Implementation (Phase #1)
// Description: Class representing a module/course composed of Assignment objects.

using System.Collections.Generic;
using System.Linq;

namespace StudentAssignmentTracker
{
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public string Instructor { get; set; }
        public int Credits { get; set; }
        public List<Assignment> Assignments { get; set; }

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