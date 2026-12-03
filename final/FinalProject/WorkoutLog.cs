public class WorkoutLog
{
    private List<Workout> workouts;

    public WorkoutLog()
    {
        workouts = new List<Workout>();
    }

    public void AddWorkout(Workout workout)
    {
        workouts.Add(workout);
    }

    public void RemoveWorkout(Workout workout)
    {
        workouts.Remove(workout);
    }

    public List<Workout> GetWorkouts()
    {
        return workouts;
    }
}
