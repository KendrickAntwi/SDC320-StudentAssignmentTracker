// Name: Kendrick Antwi
// Date: 2026-11-29
// Assignment: SDC320 Course Project - Class Implementation (Phase #1)
// Description: Concrete Assignment subclass representing a quiz with question count metadata.

using System;

namespace StudentAssignmentTracker
{
    public class Quiz : Assignment
    {
        public int QuestionCount { get; set; }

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