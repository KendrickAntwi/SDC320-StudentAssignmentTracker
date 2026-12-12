// Name: Kendrick Antwi
// Date: December 12, 2026
// Assignment: SDC320 Final Project
// Description: Quiz is a type of Assignment. It also keeps track of how many questions it has.

using System;

namespace StudentAssignmentTracker
{
    // Inheritance: Quiz gets everything from Assignment.
    public class Quiz : Assignment
    {
        public int QuestionCount { get; set; }

        // Constructor: sends the shared values up to Assignment, then sets its own.
        public Quiz(
            int assignmentId,
            int courseId,
            string title,
            DateTime dueDate,
            double pointsAvailable,
            int questionCount,
            double pointsObtained = 0,
            bool isCompleted = false)
            : base(assignmentId, courseId, title, dueDate, pointsAvailable, pointsObtained, isCompleted)
        {
            QuestionCount = questionCount;
        }

        // Polymorphism: fills in the abstract method from Assignment.
        public override string GetAssignmentType()
        {
            return "Quiz";
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Questions: {QuestionCount}";
        }
    }
}
