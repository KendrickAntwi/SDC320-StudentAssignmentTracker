// Name: Kendrick Antwi
// Date: 2026-11-29
// Purpose: Interface defining the grading contract implemented by abstract and concrete assignment classes.

namespace StudentAssignmentTracker
{
    // Abstraction via Interface: defines what grading operations a gradable item must provide
    // without dictating how the calculation or formatting is implemented.
    public interface IGradable
    {
        double CalculatePercentage();
        string GetGradeSummary();
    }
}