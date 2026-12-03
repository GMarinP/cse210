public class ReportGenerator
{
    private readonly WorkoutLog workoutLog;

    public ReportGenerator(WorkoutLog workoutLog)
    {
        this.workoutLog = workoutLog;
    }

    public string GenerateReport()
    {
        List<Workout> workouts = workoutLog.GetWorkouts();
        if (workouts.Count == 0)
            return "No workouts recorded yet.";

        return string.Join(Environment.NewLine, workouts.Select(workout => workout.GetSummary()));
    }

    public string ExportSummary()
    {
        string summary = GenerateReport();
        string fileName = "fitness-summary.txt";
        File.WriteAllText(fileName, summary);
        return Path.GetFullPath(fileName);
    }
}
