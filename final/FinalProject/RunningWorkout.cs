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
}
