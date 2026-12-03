public class ProgressTracker
{
    private int totalWorkouts;

    public ProgressTracker()
    {
        totalWorkouts = 0;
    }

    public void CalculateProgress()
    {
        // Add goal-progress calculations here.
    }

    public string GetStatistics()
    {
        return $"Total workouts: {totalWorkouts}";
    }
}
