// Name: Kendrick Antwi
// Date: 2026-11-29
// Assignment: SDC320 Course Project - Class Implementation (Phase #1)
// Description: Concrete Assignment subclass representing an exam with topics covered metadata.

using System;

namespace StudentAssignmentTracker
{
    public class Exam : Assignment
    {
        public string TopicsCovered { get; set; }

        public Exam(
            int assignmentId,
            int courseId,
            string title,
            DateTime dueDate,
            double pointsAvailable,
            string topicsCovered,
            double pointsObtained = 0,
            bool isCompleted = false)
            : base(assignmentId, courseId, title, dueDate, pointsAvailable, pointsObtained, isCompleted)
        {
            TopicsCovered = topicsCovered;
        }

        public override string GetAssignmentType()
        {
            return "Exam";
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Topics: {TopicsCovered}";
        }
    }
}