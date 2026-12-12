// Name: Kendrick Antwi
// Date: December 12, 2026
// Assignment: SDC320 Final Project
// Description: Exam is a type of Assignment. It also keeps track of the topics it covers.

using System;

namespace StudentAssignmentTracker
{
    // Inheritance: Exam gets everything from Assignment.
    public class Exam : Assignment
    {
        public string TopicsCovered { get; set; }

        // Constructor: sends the shared values up to Assignment, then sets its own.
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

        // Polymorphism: fills in the abstract method from Assignment.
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
