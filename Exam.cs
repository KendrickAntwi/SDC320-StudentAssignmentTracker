// Name: Kendrick Antwi
// Date: 2026-11-30
// Purpose: Concrete subclass of Assignment representing a major exam with proctoring and weight details.

using System;

namespace StudentAssignmentTracker
{
    public class Exam : Assignment
    {
        // Access Specifiers: public getters with private setters to protect exam configuration.
        public bool IsProctored { get; private set; }
        public double WeightPercentage { get; private set; }

        // Primary Public Constructor chaining to the protected base constructor.
        public Exam(
            int assignmentId,
            int courseId,
            string title,
            DateTime dueDate,
            double pointsAvailable,
            bool isProctored,
            double weightPercentage,
            double pointsObtained = 0,
            bool isCompleted = false)
            : base(assignmentId, courseId, title, dueDate, pointsAvailable, pointsObtained, isCompleted)
        {
            IsProctored = isProctored;
            WeightPercentage = weightPercentage;
        }

        // Overloaded Public Constructor for standard ungraded proctored exams.
        public Exam(int assignmentId, int courseId, string title, DateTime dueDate, double pointsAvailable, double weightPercentage)
            : this(assignmentId, courseId, title, dueDate, pointsAvailable, true, weightPercentage, 0, false)
        {
        }

        // Abstraction implementation: fulfills the abstract GetAssignmentType() contract.
        public override string GetAssignmentType()
        {
            return "Exam";
        }

        public override string ToString()
        {
            string proctorLabel = IsProctored ? "Proctored" : "Unproctored";
            return $"{base.ToString()} | {proctorLabel} | Weight: {WeightPercentage:0.#}%";
        }
    }
}