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

    public int GetTotalCalories()
    {
        int totalCalories = 0;
        foreach (Workout workout in _workouts)
        {
            totalCalories += workout.GetCalories();
        }

        return totalCalories;
    }

    public int GetTotalDuration()
    {
        int totalDuration = 0;
        foreach (Workout workout in _workouts)
        {
            totalDuration += workout.GetDuration();
        }

        return totalDuration;
    }

    public string GetMostCommonWorkoutType()
    {
        if (_workouts.Count == 0)
        {
            return "None";
        }

        string mostCommonType = _workouts[0].GetWorkoutType();
        int highestCount = 0;
        foreach (Workout workout in _workouts)
        {
            string workoutType = workout.GetWorkoutType();
            int currentCount = 0;
            foreach (Workout item in _workouts)
            {
                if (item.GetWorkoutType() == workoutType)
                {
                    currentCount++;
                }
            }

            if (currentCount > highestCount)
            {
                highestCount = currentCount;
                mostCommonType = workoutType;
            }
        }

        return mostCommonType;
    }

    public void Clear()
    {
        _workouts.Clear();
    }
}
