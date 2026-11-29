// Name: Kendrick Antwi
// Date: 2026-11-29
// Assignment: SDC320 Course Project - Class Implementation (Phase #1)
// Description: Interface defining grading behavior for gradable items.

namespace StudentAssignmentTracker
{
    public interface IGradable
    {
        double CalculatePercentage();
        string GetGradeSummary();
    }
}