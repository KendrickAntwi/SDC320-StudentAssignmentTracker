// Name: Kendrick Antwi
// Date: 2026-11-30
// Purpose: Interface defining core grading contract methods implemented by gradable coursework.

namespace StudentAssignmentTracker
{
    public interface IGradable
    {
        double CalculatePercentage();
        string GetGradeSummary();
    }
}