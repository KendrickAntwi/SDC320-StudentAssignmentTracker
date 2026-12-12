// Name: Kendrick Antwi
// Date: December 12, 2026
// Assignment: SDC320 Final Project
// Description: Abstract base class for Quiz and Exam. Holds the shared assignment data and grade math.

using System;

namespace StudentAssignmentTracker
{
    // Abstract class: you can't create a plain Assignment, only a Quiz or an Exam.
    // Interface: it signs the IGradable contract.
    public abstract class Assignment : IGradable
    {
        // Access specifiers: public properties so other classes can read and set the data.
        public int AssignmentId { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; }
        public DateTime DueDate { get; set; }
        public double PointsAvailable { get; set; }
        public double PointsObtained { get; set; }
        public bool IsCompleted { get; set; }

        // Constructor: protected, so only Quiz and Exam can call it with base(...).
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

        // Abstract method: every subclass has to say what type it is.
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

        // Polymorphism: Quiz and Exam override this and add their own details.
        public override string ToString()
        {
            string status = IsCompleted ? "Completed" : "Pending";
            return $"[{GetAssignmentType()}] {Title} | Due: {DueDate:MM/dd/yyyy} | " +
                   $"Grade: {GetGradeSummary()} | Status: {status}";
        }
    }
}
