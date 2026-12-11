public class ProgressTracker
{
    private int _totalWorkouts;
    private int _totalCalories;
    private int _totalMinutes;

    public ProgressTracker()
    {
        _totalWorkouts = 0;
    }

    public void CalculateProgress(WorkoutLog workoutLog)
    {
        _totalWorkouts = workoutLog.GetWorkouts().Count;
        _totalCalories = workoutLog.GetTotalCalories();
        _totalMinutes = workoutLog.GetTotalDuration();
    }

    public string GetStatistics()
    {
        return $"Total workouts: {_totalWorkouts}\nTotal time exercised: {_totalMinutes} minutes\nTotal calories: {_totalCalories}";
    }
}
