// Name: Kendrick Antwi
// Date: December 12, 2026
// Assignment: SDC320 Final Project
// Description: Interface that says what a gradable item has to be able to do.

namespace StudentAssignmentTracker
{
    // Interface: lists the methods only. Assignment decides how they work.
    public interface IGradable
    {
        double CalculatePercentage();
        string GetGradeSummary();
    }
}
