// Name: Kendrick Antwi
// Date: 2026-11-29
// Purpose: Abstract base class representing a generic gradable assignment with shared properties,
//          grade calculations, and polymorphic display methods.

using System;

namespace StudentAssignmentTracker
{
    // Abstraction: marked 'abstract' so generic assignments cannot be instantiated directly;
    // concrete subclasses (Quiz, Exam) must implement GetAssignmentType().
    public abstract class Assignment : IGradable
    {
        // Access Specifiers: public properties expose controlled read/write access to assignment data.
        public int AssignmentId { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; }
        public DateTime DueDate { get; set; }
        public double PointsAvailable { get; set; }
        public double PointsObtained { get; set; }
        public bool IsCompleted { get; set; }

        // Protected Constructor: restricted to derived classes (Quiz and Exam) via ': base(...)'
        // so common assignment state is always initialized consistently.
        protected Assignment(
            int assignmentId,
            int courseId,
            string title,
            DateTime dueDate,
            double pointsAvailable,
            double pointsObtained = 0,
            bool isCompleted = false)
        {
            AssignmentId = assignmentId;
            CourseId = courseId;
            Title = title;
            DueDate = dueDate;
            PointsAvailable = pointsAvailable;
            PointsObtained = pointsObtained;
            IsCompleted = isCompleted;
        }

        // Abstract method enforced on all subclasses.
        public abstract string GetAssignmentType();

        public virtual double CalculatePercentage()
        {
            if (PointsAvailable <= 0)
            {
                return 0.0;
            }

            return (PointsObtained / PointsAvailable) * 100.0;
        }

        public virtual string GetGradeSummary()
        {
            return $"{PointsObtained:0.##}/{PointsAvailable:0.##} ({CalculatePercentage():0.0}%)";
        }

        public string GetSummary()
        {
            return GetGradeSummary();
        }

        public void MarkCompleted(double? pointsObtained = null)
        {
            IsCompleted = true;
            if (pointsObtained.HasValue)
            {
                PointsObtained = pointsObtained.Value;
            }
        }

        public override string ToString()
        {
            string status = IsCompleted ? "Completed" : "Pending";
            return $"[{GetAssignmentType()}] {Title} | Due: {DueDate:yyyy-MM-dd} | " +
                   $"Grade: {GetGradeSummary()} | Status: {status}";
        }
    }
}