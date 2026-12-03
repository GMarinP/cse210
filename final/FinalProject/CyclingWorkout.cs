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
}
