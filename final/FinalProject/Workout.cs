public class Workout
{
    private DateTime _date;
    private int _duration;
    private int _caloriesBurned;

    public Workout(DateTime date, int duration)
    {
        _date = date;
        _duration = duration;
        _caloriesBurned = 0;
    }

    public virtual string GetSummary()
    {
        return $"Workout on {_date:d}: {_duration} minutes, {_caloriesBurned} calories.";
    }

    public virtual int CalculateCalories()
    {
        return _caloriesBurned;
    }

    public DateTime GetDate() => _date;

    public int GetDuration() => _duration;

    public int GetCalories()
    {
        return CalculateCalories();
    }

    public virtual string GetWorkoutType() => "Workout";

    public virtual string GetExerciseData() => string.Empty;
}

public class RunningWorkout : Workout
{
    private double _distance;
    private double _averagePace;

    public RunningWorkout(DateTime date, int duration, double distance)
        : this(date, duration, distance, distance == 0 ? 0 : duration / distance)
    {
    }

    public RunningWorkout(DateTime date, int duration, double distance, double averagePace)
        : base(date, duration)
    {
        _distance = distance;
        _averagePace = averagePace;
    }

    public override int CalculateCalories()
    {
        return (int)(_distance * 100);
    }

    public override string GetSummary()
    {
        return $"Running: {_distance:0.0} miles, pace {_averagePace:0.0} min/mile, {GetDuration()} minutes, " +
               $"{CalculateCalories()} calories on {GetDate():d}.";
    }

    public override string GetWorkoutType() => "Running";

    public override string GetExerciseData() => $"Distance: {_distance:0.0} miles; Average pace: {_averagePace:0.0} min/mile";

    public double GetDistance() => _distance;

    public double GetAveragePace() => _averagePace;
}

public class CyclingWorkout : Workout
{
    private double _distance;
    private double _speed;

    public CyclingWorkout(DateTime date, int duration, double distance)
        : this(date, duration, distance, distance == 0 ? 0 : distance / (duration / 60.0))
    {
    }

    public CyclingWorkout(DateTime date, int duration, double distance, double speed)
        : base(date, duration)
    {
        _distance = distance;
        _speed = speed;
    }

    public override int CalculateCalories()
    {
        return (int)(_distance * 50);
    }

    public override string GetSummary()
    {
        return $"Cycling: {_distance:0.0} miles, speed {_speed:0.0} mph, {GetDuration()} minutes, " +
               $"{CalculateCalories()} calories on {GetDate():d}.";
    }

    public override string GetWorkoutType() => "Cycling";

    public override string GetExerciseData() => $"Distance: {_distance:0.0} miles; Speed: {_speed:0.0} mph";

    public double GetDistance() => _distance;

    public double GetSpeed() => _speed;
}

public class SwimmingWorkout : Workout
{
    private int _laps;
    private double _poolLength;

    public SwimmingWorkout(DateTime date, int duration, int laps, double poolLength)
        : base(date, duration)
    {
        _laps = laps;
        _poolLength = poolLength;
    }

    public override int CalculateCalories()
    {
        return Math.Max(1, GetDuration() * 8);
    }

    public override string GetSummary()
    {
        return $"Swimming: {_laps} laps in a {_poolLength:0.0} meter pool, " +
               $"{GetDuration()} minutes, {CalculateCalories()} calories on {GetDate():d}.";
    }

    public override string GetWorkoutType() => "Swimming";

    public override string GetExerciseData() => $"Laps: {_laps}; Pool length: {_poolLength:0.0} meters";

    public int GetLaps() => _laps;

    public double GetPoolLength() => _poolLength;
}
