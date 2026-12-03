public class RunningWorkout : Workout
{
    private double distance;

    public RunningWorkout(DateTime date, int duration, double distance)
        : base(date, duration)
    {
        this.distance = distance;
    }

    public override int CalculateCalories()
    {
        return (int)(distance * 100);
    }

    public override string GetSummary()
    {
        return $"Running: {distance:0.0} miles, {GetDuration()} minutes, " +
               $"{CalculateCalories()} calories on {GetDate():d}.";
    }
}
