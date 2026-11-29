// Name: Kendrick Antwi
// Date: 2026-11-29
// Purpose: Concrete Assignment subclass representing a Quiz with question count metadata.

using System;

namespace StudentAssignmentTracker
{
    public class Quiz : Assignment
    {
        public int QuestionCount { get; set; }

        // Public Constructor: chains to the protected base Assignment constructor using ': base(...)'
        // and initializes Quiz-specific QuestionCount.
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