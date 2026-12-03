public class StrengthWorkout : Workout
{
    private int sets;
    private int reps;

    public StrengthWorkout(DateTime date, int duration, int sets, int reps)
        : base(date, duration)
    {
        this.sets = sets;
        this.reps = reps;
    }

    public override int CalculateCalories()
    {
        return sets * reps * 2;
    }

    public override string GetSummary()
    {
        return $"Strength: {sets} sets x {reps} reps, {GetDuration()} minutes, " +
               $"{CalculateCalories()} calories on {GetDate():d}.";
    }
}
