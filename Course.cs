// Name: Kendrick Antwi
// Date: 2026-11-30
// Purpose: Represents an academic course composed of Assignment objects and calculates overall grades.

using System.Collections.Generic;
using System.Linq;

namespace StudentAssignmentTracker
{
    public class Course
    {
        // Access Specifiers: public getters with private setters prevent external tampering;
        // internal backing list is private and exposed as a read-only collection.
        public int CourseId { get; private set; }
        public string CourseCode { get; private set; }
        public string CourseName { get; private set; }
        public string Instructor { get; private set; }
        public int Credits { get; private set; }

        private readonly List<Assignment> _assignments;
        public IReadOnlyList<Assignment> Assignments => _assignments.AsReadOnly();

        // Primary Public Constructor.
        public Course(int courseId, string courseCode, string courseName, string instructor, int credits)
        {
            CourseId = courseId;
            CourseCode = courseCode;
            CourseName = courseName;
            Instructor = instructor;
            Credits = credits;
            _assignments = new List<Assignment>();
        }

        // Overloaded Public Constructor defaulting to 3 credits.
        public Course(int courseId, string courseCode, string courseName, string instructor)
            : this(courseId, courseCode, courseName, instructor, 3)
        {
        }

        public void AddAssignment(Assignment assignment)
        {
            if (assignment != null)
            {
                _assignments.Add(assignment);
            }
        }

        // Private helper method only needed inside Course for grade computation.
        private double GetTotalAvailablePoints()
        {
            return _assignments.Sum(a => a.PointsAvailable);
        }

        public double CalculateCoursePercentage()
        {
            double totalAvailable = GetTotalAvailablePoints();
            if (totalAvailable <= 0)
            {
                return 0.0;
            }

            double totalObtained = _assignments.Sum(a => a.PointsObtained);
            return (totalObtained / totalAvailable) * 100.0;
        }

        public override string ToString()
        {
            return $"{CourseCode}: {CourseName} (Instructor: {Instructor}, Credits: {Credits}) | " +
                   $"Current Grade: {CalculateCoursePercentage():0.0}% | Assignments: {_assignments.Count}";
        }
    }
}