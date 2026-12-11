public class User
{
    private string _name;
    private int _age;
    private double _weight;
    private List<Goal> _goals = new();

    public User(string name, int age, double weight)
    {
        _name = name;
        _age = age;
        _weight = weight;
    }

    public void SetGoal(WorkoutLog workoutLog)
    {
        Console.WriteLine("Goal type: 1. Workouts per week  2. Running miles per month  3. Calories burned");
        string goalType = Console.ReadLine() switch
        {
            "2" => "miles",
            "3" => "calories",
            _ => "workouts"
        };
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

    public List<Goal> GetGoals() => new(_goals);

    public List<Goal> GetActiveGoals() => _goals.Where(goal => !goal.IsCompleted()).ToList();

    public List<string> ConsumeCompletionMessages() => _goals
        .Select(goal => goal.ConsumeCompletionMessage())
        .Where(message => !string.IsNullOrWhiteSpace(message))
        .ToList();

    public string GetName() => _name;

    public int GetAge() => _age;

    public double GetWeight() => _weight;

    public void SetGoals(IEnumerable<Goal> savedGoals) => _goals = savedGoals.ToList();

    private static int GetMetric(WorkoutLog workoutLog, string goalType)
    {
        return goalType switch
        {
            "calories" => workoutLog.GetTotalCalories(),
            "miles" => (int)workoutLog.GetWorkouts().OfType<RunningWorkout>().Sum(workout => workout.GetDistance()),
            _ => workoutLog.GetWorkouts().Count
        };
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
