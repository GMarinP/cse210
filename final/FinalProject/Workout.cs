public class Workout
{
    private DateTime date;
    private int duration;
    private int caloriesBurned;

    public Workout(DateTime date, int duration)
    {
        this.date = date;
        this.duration = duration;
        caloriesBurned = 0;
    }

    public virtual string GetSummary()
    {
        return $"Workout on {date:d}: {duration} minutes, {caloriesBurned} calories.";
    }

    public virtual int CalculateCalories()
    {
        return caloriesBurned;
    }
}
