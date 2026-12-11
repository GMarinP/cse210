using System.Text.Json;

public class FitnessManager
{
    private User _user;
    private WorkoutLog _workoutLog;
    private ProgressTracker _progressTracker;
    private ReportGenerator _reportGenerator;

    public FitnessManager()
    {
        _workoutLog = new WorkoutLog();
        _progressTracker = new ProgressTracker();
        _reportGenerator = new ReportGenerator(_workoutLog);
    }

    public void StartProgram()
    {
        Console.WriteLine("Welcome to Personal Fitness Tracker!");
        CreateUser();
        bool running = true;
        while (running)
        {
            Console.WriteLine("\n1. Set goal\n2. Add workout\n3. View progress\n4. View report\n5. Export report\n6. Save data\n7. Load data\n8. Exit");
            Console.Write("Choose an option: ");
            switch (Console.ReadLine())
            {
                case "1": _user.SetGoal(_workoutLog); UpdateGoalProgress(); break;
                case "2": AddWorkout(); UpdateGoalProgress(); break;
                case "3": ViewProgress(); break;
                case "4": ShowReport(); break;
                case "5": ExportReport(); break;
                case "6": SaveData(); break;
                case "7": LoadData(); break;
                case "8": running = false; break;
                default: Console.WriteLine("Please choose an option from 1 to 8."); break;
            }
        }
        Console.WriteLine("Thanks for using Personal Fitness Tracker!");
    }

    public void SaveData()
    {
        if (_user == null)
        {
            Console.WriteLine("Create a user before saving data.");
            return;
        }

        FitnessData data = new FitnessData();
        data.Name = _user.GetName();
        data.Age = _user.GetAge();
        data.Weight = _user.GetWeight();

        foreach (Goal goal in _user.GetGoals())
        {
            GoalData goalData = new GoalData();
            goalData.Type = goal.GetGoalType();
            goalData.Target = goal.GetTargetValue();
            goalData.StartingValue = goal.GetStartingValue();
            goalData.CurrentValue = goal.GetCurrentValue();
            goalData.CompletionMessagePending = goal.HasCompletionMessagePending();
            data.Goals.Add(goalData);
        }

        foreach (Workout workout in _workoutLog.GetWorkouts())
        {
            data.Workouts.Add(CreateWorkoutData(workout));
        }
        File.WriteAllText("fitness-data.json", JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine("Data saved to fitness-data.json.");
    }

    public void LoadData()
    {
        if (!File.Exists("fitness-data.json"))
        {
            Console.WriteLine("No saved data was found.");
            return;
        }

        FitnessData data = JsonSerializer.Deserialize<FitnessData>(File.ReadAllText("fitness-data.json"));
        if (data == null) return;
        _user = new User(data.Name, data.Age, data.Weight);
        List<Goal> loadedGoals = new List<Goal>();
        foreach (GoalData goal in data.Goals)
        {
            Goal loadedGoal = new Goal(goal.Target, goal.Type, goal.StartingValue, goal.CurrentValue);
            loadedGoal.SetCompletionMessagePending(goal.CompletionMessagePending);
            loadedGoals.Add(loadedGoal);
        }
        _user.SetGoals(loadedGoals);
        _workoutLog.Clear();
        foreach (WorkoutData savedWorkout in data.Workouts)
            _workoutLog.AddWorkout(CreateWorkout(savedWorkout));
        UpdateGoalProgress();
        Console.WriteLine("Saved profile, goal, and workouts loaded.");
    }

    private void CreateUser()
    {
        Console.Write("Your name: ");
        string name = Console.ReadLine() ?? "Athlete";
        _user = new User(name, ReadInt("Your age: "), ReadDouble("Your weight in pounds: "));
    }

    private void AddWorkout()
    {
        Console.WriteLine("Workout type: 1. Running  2. Cycling  3. Swimming");
        string type = Console.ReadLine() ?? "1";
        DateTime date = ReadDate();
        int duration = ReadInt("Duration in minutes: ");
        Workout workout;
        if (type == "2")
        {
            double distance = ReadDouble("Distance in miles: ");
            double speed = ReadDouble("Speed in mph: ");
            workout = new CyclingWorkout(date, duration, distance, speed);
        }
        else if (type == "3")
        {
            int laps = ReadInt("Laps: ");
            double poolLength = ReadDouble("Pool length in meters: ");
            workout = new SwimmingWorkout(date, duration, laps, poolLength);
        }
        else
        {
            double distance = ReadDouble("Distance in miles: ");
            double pace = ReadDouble("Average pace in minutes per mile: ");
            workout = new RunningWorkout(date, duration, distance, pace);
        }
        _workoutLog.AddWorkout(workout);
        Console.WriteLine($"Added: {workout.GetSummary()}");
    }

    private void ViewProgress()
    {
        UpdateGoalProgress();
        _progressTracker.CalculateProgress(_workoutLog);
        Console.WriteLine(_progressTracker.GetStatistics());
        _user.ViewProgress();
    }

    private void ShowReport()
    {
        List<string> completionMessages = _user.ConsumeCompletionMessages();
        Console.WriteLine(_reportGenerator.GenerateReport(_user.GetActiveGoals(), completionMessages));
    }

    private void ExportReport()
    {
        List<string> completionMessages = _user.ConsumeCompletionMessages();
        Console.WriteLine($"Report exported to {_reportGenerator.ExportSummary(_user.GetActiveGoals(), completionMessages)}");
    }

    private void UpdateGoalProgress()
    {
        if (_user == null)
        {
            return;
        }
        foreach (Goal goal in _user.GetGoals())
        {
            int value = 0;
            if (goal.GetGoalType() == "calories")
            {
                value = _workoutLog.GetTotalCalories();
            }
            else if (goal.GetGoalType() == "miles")
            {
                foreach (Workout workout in _workoutLog.GetWorkouts())
                {
                    RunningWorkout runningWorkout = workout as RunningWorkout;
                    if (runningWorkout != null)
                    {
                        value += (int)runningWorkout.GetDistance();
                    }
                }
            }
            else
            {
                value = _workoutLog.GetWorkouts().Count;
            }

            goal.UpdateProgress(value);
        }
    }

    private static WorkoutData CreateWorkoutData(Workout workout)
    {
        WorkoutData data = new WorkoutData();
        data.Type = workout.GetWorkoutType();
        data.Date = workout.GetDate();
        data.Duration = workout.GetDuration();
        RunningWorkout running = workout as RunningWorkout;
        if (running != null)
        {
            data.Distance = running.GetDistance();
            data.Pace = running.GetAveragePace();
        }

        CyclingWorkout cycling = workout as CyclingWorkout;
        if (cycling != null)
        {
            data.Distance = cycling.GetDistance();
            data.Speed = cycling.GetSpeed();
        }

        SwimmingWorkout swimming = workout as SwimmingWorkout;
        if (swimming != null)
        {
            data.Laps = swimming.GetLaps();
            data.PoolLength = swimming.GetPoolLength();
        }
        return data;
    }

    private static Workout CreateWorkout(WorkoutData data)
    {
        if (data.Type == "Cycling")
        {
            return new CyclingWorkout(data.Date, data.Duration, data.Distance, data.Speed);
        }

        if (data.Type == "Swimming")
        {
            return new SwimmingWorkout(data.Date, data.Duration, data.Laps, data.PoolLength);
        }

        return new RunningWorkout(data.Date, data.Duration, data.Distance, data.Pace);
    }

    private static DateTime ReadDate()
    {
        Console.Write("Date (yyyy-MM-dd, blank for today): ");
        string input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? DateTime.Today :
            DateTime.TryParse(input, out DateTime date) ? date : DateTime.Today;
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= 0) return value;
            Console.WriteLine("Please enter a non-negative whole number.");
        }
    }

    private static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out double value) && value >= 0) return value;
            Console.WriteLine("Please enter a non-negative number.");
        }
    }

    private class FitnessData
    {
        public string Name { get; set; } = "Athlete";
        public int Age { get; set; }
        public double Weight { get; set; }
        public List<GoalData> Goals { get; set; } = new List<GoalData>();
        public List<WorkoutData> Workouts { get; set; } = new List<WorkoutData>();
    }

    private class GoalData
    {
        public string Type { get; set; } = "workouts";
        public int Target { get; set; }
        public int StartingValue { get; set; }
        public int CurrentValue { get; set; }
        public bool CompletionMessagePending { get; set; }
    }

    private class WorkoutData
    {
        public string Type { get; set; } = "Running";
        public DateTime Date { get; set; }
        public int Duration { get; set; }
        public double Distance { get; set; }
        public double Pace { get; set; }
        public double Speed { get; set; }
        public int Laps { get; set; }
        public double PoolLength { get; set; }
    }
}
