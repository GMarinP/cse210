public class CyclingWorkout : Workout
{
    private double distance;

    public CyclingWorkout(DateTime date, int duration, double distance)
        : base(date, duration)
    {
        this.distance = distance;
    }

    public override int CalculateCalories()
    {
        return (int)(distance * 50);
    }

    public override string GetSummary()
    {
        return $"Cycling: {distance:0.0} miles, {GetDuration()} minutes, " +
               $"{CalculateCalories()} calories on {GetDate():d}.";
    }
}
