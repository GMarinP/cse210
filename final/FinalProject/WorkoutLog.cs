public class WorkoutLog
{
    private List<Workout> _workouts;

    public WorkoutLog()
    {
        _workouts = new List<Workout>();
    }

    public void AddWorkout(Workout workout)
    {
        _workouts.Add(workout);
    }

    public void RemoveWorkout(Workout workout)
    {
        _workouts.Remove(workout);
    }

    public List<Workout> GetWorkouts()
    {
        return new List<Workout>(_workouts);
    }

    public int GetTotalCalories() => _workouts.Sum(workout => workout.GetCalories());

    public int GetTotalDuration() => _workouts.Sum(workout => workout.GetDuration());

    public string GetMostCommonWorkoutType()
    {
        return _workouts.Count == 0 ? "None" : _workouts.GroupBy(workout => workout.GetWorkoutType())
            .OrderByDescending(group => group.Count()).First().Key;
    }

    public void Clear() => _workouts.Clear();
}
