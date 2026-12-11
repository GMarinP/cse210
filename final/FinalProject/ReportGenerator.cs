public class ReportGenerator
{
    private readonly WorkoutLog _workoutLog;

    public ReportGenerator(WorkoutLog workoutLog)
    {
        _workoutLog = workoutLog;
    }

    public string GenerateReport()
    {
        return GenerateReport(new List<Goal>(), new List<string>());
    }

    public string GenerateReport(List<Goal> goals)
    {
        return GenerateReport(goals, new List<string>());
    }

    public string GenerateReport(List<Goal> goals, List<string> completionMessages)
    {
        List<Workout> workouts = _workoutLog.GetWorkouts();
        List<Goal> activeGoals = new List<Goal>();
        foreach (Goal goal in goals)
        {
            if (!goal.IsCompleted())
            {
                activeGoals.Add(goal);
            }
        }

        string goalSummary = "No active goals.";
        if (activeGoals.Count > 0)
        {
            goalSummary = "";
            foreach (Goal goal in activeGoals)
            {
                goalSummary += $"- {goal.GetSummary()}\n";
            }
        }

        string completionSummary = "";
        foreach (string message in completionMessages)
        {
            completionSummary += $"\n{message}";
        }

        if (workouts.Count == 0)
        {
            return $"Fitness Progress Report\nNo workouts recorded yet.\n{completionSummary}\n{goalSummary}";
        }

        string workoutDetails = "";
        foreach (Workout workout in workouts)
        {
            workoutDetails += $"- {workout.GetSummary()} ({workout.GetExerciseData()})\n";
        }

        return $"Fitness Progress Report\n" +
               $"Total workouts completed: {workouts.Count}\n" +
               $"Total time exercised: {_workoutLog.GetTotalDuration()} minutes\n" +
               $"Calories burned: {_workoutLog.GetTotalCalories()}\n" +
               $"Most common workout: {_workoutLog.GetMostCommonWorkoutType()}\n" +
               $"{completionSummary}\n{goalSummary}\n\nWorkout details:\n" +
               workoutDetails;
    }

    public string ExportSummary()
    {
        return ExportSummary(new List<Goal>());
    }

    public string ExportSummary(List<Goal> goals)
    {
        string summary = GenerateReport(goals);
        string fileName = "fitness-summary.txt";
        File.WriteAllText(fileName, summary);
        return Path.GetFullPath(fileName);
    }

    public string ExportSummary(List<Goal> goals, List<string> completionMessages)
    {
        string summary = GenerateReport(goals, completionMessages);
        string fileName = "fitness-summary.txt";
        File.WriteAllText(fileName, summary);
        return Path.GetFullPath(fileName);
    }
}
