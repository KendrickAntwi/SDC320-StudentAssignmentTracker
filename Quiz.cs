// Name: Kendrick Antwi
// Date: 2026-11-30
// Purpose: Concrete subclass of Assignment representing a quiz with question count and time limit.

using System;

namespace StudentAssignmentTracker
{
    public class Quiz : Assignment
    {
        // Access Specifiers: public getters with private setters so quiz metadata is controlled internally.
        public int QuestionCount { get; private set; }
        public int TimeLimitMinutes { get; private set; }

        // Primary Public Constructor chaining to the protected base constructor.
        public Quiz(
            int assignmentId,
            int courseId,
            string title,
            DateTime dueDate,
            double pointsAvailable,
            int questionCount,
            int timeLimitMinutes,
            double pointsObtained = 0,
            bool isCompleted = false)
            : base(assignmentId, courseId, title, dueDate, pointsAvailable, pointsObtained, isCompleted)
        {
            QuestionCount = questionCount;
            TimeLimitMinutes = timeLimitMinutes;
        }

        // Overloaded Public Constructor for quick ungraded quiz creation with default 15-minute limit.
        public Quiz(int assignmentId, int courseId, string title, DateTime dueDate, double pointsAvailable, int questionCount)
            : this(assignmentId, courseId, title, dueDate, pointsAvailable, questionCount, 15, 0, false)
        {
        }

        // Abstraction implementation: fulfills the abstract GetAssignmentType() contract.
        public override string GetAssignmentType()
        {
            return "Quiz";
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Questions: {QuestionCount} ({TimeLimitMinutes} mins)";
        }
    }
}