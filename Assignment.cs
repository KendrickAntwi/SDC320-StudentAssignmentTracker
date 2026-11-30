// Name: Kendrick Antwi
// Date: 2026-11-30
// Purpose: Abstract base class representing a generic gradable assignment with shared properties,
//          grade calculations, and polymorphic display methods.

using System;

namespace StudentAssignmentTracker
{
    // Abstraction: marked 'abstract' so generic assignments cannot be instantiated directly;
    // concrete subclasses (Quiz, Exam) must implement GetAssignmentType().
    public abstract class Assignment : IGradable
    {
        // Access Specifiers: public getters expose read access while protected setters
        // restrict direct property mutation to this class and derived subclasses.
        public int AssignmentId { get; protected set; }
        public int CourseId { get; protected set; }
        public string Title { get; protected set; }
        public DateTime DueDate { get; protected set; }
        public double PointsAvailable { get; protected set; }
        public double PointsObtained { get; protected set; }
        public bool IsCompleted { get; protected set; }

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

        // Overloaded Protected Constructor: creates a new ungraded assignment defaulting to 0 points.
        protected Assignment(
            int assignmentId,
            int courseId,
            string title,
            DateTime dueDate,
            double pointsAvailable)
            : this(assignmentId, courseId, title, dueDate, pointsAvailable, 0, false)
        {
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

        public void RecordScore(double pointsObtained)
        {
            if (pointsObtained >= 0)
            {
                PointsObtained = pointsObtained;
                IsCompleted = true;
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