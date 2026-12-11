public class ReportGenerator
{
    private readonly WorkoutLog _workoutLog;

    public ReportGenerator(WorkoutLog workoutLog)
    {
        _workoutLog = workoutLog;
    }

    public string GenerateReport()
    {
        return GenerateReport(Array.Empty<Goal>(), Array.Empty<string>());
    }

    public string GenerateReport(IEnumerable<Goal> goals)
    {
        return GenerateReport(goals, Array.Empty<string>());
    }

    public string GenerateReport(IEnumerable<Goal> goals, IEnumerable<string> completionMessages)
    {
        List<Workout> workouts = _workoutLog.GetWorkouts();
        List<Goal> activeGoals = goals.Where(goal => !goal.IsCompleted()).ToList();
        string goalSummary = activeGoals.Count == 0 ? "No active goals." :
            string.Join(Environment.NewLine, activeGoals.Select(goal => $"- {goal.GetSummary()}"));
        string completionSummary = string.Join(Environment.NewLine,
            completionMessages.Select(message => $"\n{message}"));
        if (workouts.Count == 0)
            return $"Fitness Progress Report\nNo workouts recorded yet.\n{completionSummary}\n{goalSummary}";
        return $"Fitness Progress Report\n" +
               $"Total workouts completed: {workouts.Count}\n" +
               $"Total time exercised: {_workoutLog.GetTotalDuration()} minutes\n" +
               $"Calories burned: {_workoutLog.GetTotalCalories()}\n" +
               $"Most common workout: {_workoutLog.GetMostCommonWorkoutType()}\n" +
               $"{completionSummary}\n{goalSummary}\n\nWorkout details:\n" +
               string.Join(Environment.NewLine, workouts.Select(workout => $"- {workout.GetSummary()} ({workout.GetExerciseData()})"));
    }

    public string ExportSummary()
    {
        return ExportSummary(Array.Empty<Goal>());
    }

    public string ExportSummary(IEnumerable<Goal> goals)
    {
        string summary = GenerateReport(goals);
        string fileName = "fitness-summary.txt";
        File.WriteAllText(fileName, summary);
        return Path.GetFullPath(fileName);
    }

    public string ExportSummary(IEnumerable<Goal> goals, IEnumerable<string> completionMessages)
    {
        string summary = GenerateReport(goals, completionMessages);
        string fileName = "fitness-summary.txt";
        File.WriteAllText(fileName, summary);
        return Path.GetFullPath(fileName);
    }
}
