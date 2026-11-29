// Name: Kendrick Antwi
// Date: 2026-11-29
// Assignment: SDC320 Course Project - Class Implementation (Phase #1)
// Description: Abstract base class for assignments implementing IGradable with shared
//              properties, completion tracking, and polymorphic formatting.

using System;

namespace StudentAssignmentTracker
{
    public abstract class Assignment : IGradable
    {
        public int AssignmentId { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; }
        public DateTime DueDate { get; set; }
        public double PointsAvailable { get; set; }
        public double PointsObtained { get; set; }
        public bool IsCompleted { get; set; }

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