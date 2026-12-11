public class User
{
    private string _name;
    private int _age;
    private double _weight;
    private List<Goal> _goals = new List<Goal>();

    public User(string name, int age, double weight)
    {
        _name = name;
        _age = age;
        _weight = weight;
    }

    public void SetGoal(WorkoutLog workoutLog)
    {
        Console.WriteLine("Goal type: 1. Workouts per week  2. Running miles per month  3. Calories burned");
        string choice = Console.ReadLine();
        string goalType = "workouts";
        if (choice == "2")
        {
            goalType = "miles";
        }
        else if (choice == "3")
        {
            goalType = "calories";
        }
        int targetValue = ReadInt("Target value: ");
        int startingValue = workoutLog == null ? 0 : GetMetric(workoutLog, goalType);
        _goals.Add(new Goal(targetValue, goalType, startingValue));
        Console.WriteLine("Goal saved.");
    }

    public void ViewProgress()
    {
        Console.WriteLine($"{_name}, age {_age}, weight {_weight:0.0}.");
        List<Goal> activeGoals = GetActiveGoals();
        if (activeGoals.Count == 0)
            Console.WriteLine("No active goals.");
        foreach (Goal goal in activeGoals)
            Console.WriteLine(goal.GetSummary());
    }

    public List<Goal> GetGoals()
    {
        return new List<Goal>(_goals);
    }

    public List<Goal> GetActiveGoals()
    {
        List<Goal> activeGoals = new List<Goal>();
        foreach (Goal goal in _goals)
        {
            if (!goal.IsCompleted())
            {
                activeGoals.Add(goal);
            }
        }

        return activeGoals;
    }

    public List<string> ConsumeCompletionMessages()
    {
        List<string> messages = new List<string>();
        foreach (Goal goal in _goals)
        {
            string message = goal.ConsumeCompletionMessage();
            if (!string.IsNullOrWhiteSpace(message))
            {
                messages.Add(message);
            }
        }

        return messages;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetAge()
    {
        return _age;
    }

    public double GetWeight()
    {
        return _weight;
    }

    public void SetGoals(List<Goal> savedGoals)
    {
        _goals = new List<Goal>(savedGoals);
    }

    private static int GetMetric(WorkoutLog workoutLog, string goalType)
    {
        if (goalType == "calories")
        {
            return workoutLog.GetTotalCalories();
        }

        if (goalType == "miles")
        {
            int miles = 0;
            foreach (Workout workout in workoutLog.GetWorkouts())
            {
                RunningWorkout runningWorkout = workout as RunningWorkout;
                if (runningWorkout != null)
                {
                    miles += (int)runningWorkout.GetDistance();
                }
            }

            return miles;
        }

        return workoutLog.GetWorkouts().Count;
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= 0)
                return value;
            Console.WriteLine("Please enter a non-negative whole number.");
        }
    }
}
