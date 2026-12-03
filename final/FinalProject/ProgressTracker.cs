public class ProgressTracker
{
    private int totalWorkouts;
    private int totalCalories;

    public ProgressTracker()
    {
        totalWorkouts = 0;
    }

    public void CalculateProgress(WorkoutLog workoutLog)
    {
        totalWorkouts = workoutLog.GetWorkouts().Count;
        totalCalories = workoutLog.GetTotalCalories();
    }

    public string GetStatistics()
    {
        return $"Total workouts: {totalWorkouts}\nTotal calories: {totalCalories}";
    }
}
