public class FitnessManager
{
    private User user;
    private WorkoutLog workoutLog;
    private ProgressTracker progressTracker;
    private ReportGenerator reportGenerator;

    public FitnessManager()
    {
        workoutLog = new WorkoutLog();
        progressTracker = new ProgressTracker();
        reportGenerator = new ReportGenerator(workoutLog);
    }

    public void StartProgram()
    {
        Console.WriteLine("Welcome to Personal Fitness Tracker!");
        CreateUser();

        bool running = true;
        while (running)
        {
            Console.WriteLine("\n1. Set goal\n2. Add workout\n3. View progress\n4. View report\n5. Save data\n6. Load data\n7. Exit");
            Console.Write("Choose an option: ");
            switch (Console.ReadLine())
            {
                case "1": user.SetGoal(); break;
                case "2": AddWorkout(); break;
                case "3": ViewProgress(); break;
                case "4": Console.WriteLine(reportGenerator.GenerateReport()); break;
                case "5": SaveData(); break;
                case "6": LoadData(); break;
                case "7": running = false; break;
                default: Console.WriteLine("Please choose an option from 1 to 7."); break;
            }
        }

        Console.WriteLine("Thanks for using Personal Fitness Tracker!");
    }

    public void SaveData()
    {
        List<string> lines = new() { user.GetName() };
        lines.AddRange(workoutLog.GetWorkouts().Select(workout =>
            $"{workout.GetType().Name}|{workout.GetDate():O}|{workout.GetDuration()}|{workout.GetCalories()}"));
        File.WriteAllLines("fitness-data.txt", lines);
        Console.WriteLine("Data saved to fitness-data.txt.");
    }

    public void LoadData()
    {
        if (!File.Exists("fitness-data.txt"))
        {
            Console.WriteLine("No saved data was found.");
            return;
        }

        string[] lines = File.ReadAllLines("fitness-data.txt");
        foreach (string line in lines.Skip(1))
        {
            string[] parts = line.Split('|');
            if (parts.Length < 4 || !DateTime.TryParse(parts[1], out DateTime date) ||
                !int.TryParse(parts[2], out int duration))
                continue;

            Workout workout = parts[0] switch
            {
                nameof(RunningWorkout) => new RunningWorkout(date, duration, int.Parse(parts[3]) / 100.0),
                nameof(CyclingWorkout) => new CyclingWorkout(date, duration, int.Parse(parts[3]) / 50.0),
                _ => new StrengthWorkout(date, duration, 1, int.Parse(parts[3]) / 2)
            };
            workoutLog.AddWorkout(workout);
        }
        Console.WriteLine("Saved workouts loaded.");
    }

    private void CreateUser()
    {
        Console.Write("Your name: ");
        string name = Console.ReadLine() ?? "Athlete";
        user = new User(name, ReadInt("Your age: "), ReadDouble("Your weight: "));
    }

    private void AddWorkout()
    {
        Console.WriteLine("Workout type: 1. Running  2. Cycling  3. Strength");
        string type = Console.ReadLine() ?? "1";
        int duration = ReadInt("Duration in minutes: ");
        Workout workout = type switch
        {
            "2" => new CyclingWorkout(DateTime.Today, duration, ReadDouble("Distance in miles: ")),
            "3" => new StrengthWorkout(DateTime.Today, duration, ReadInt("Sets: "), ReadInt("Reps per set: ")),
            _ => new RunningWorkout(DateTime.Today, duration, ReadDouble("Distance in miles: "))
        };
        workoutLog.AddWorkout(workout);
        Console.WriteLine($"Added: {workout.GetSummary()}");
    }

    private void ViewProgress()
    {
        progressTracker.CalculateProgress(workoutLog);
        Console.WriteLine(progressTracker.GetStatistics());
        user.ViewProgress();
        if (user.GetGoal() != null)
        {
            int value = user.GetGoal().GetGoalType().Equals("calories", StringComparison.OrdinalIgnoreCase)
                ? workoutLog.GetTotalCalories() : workoutLog.GetWorkouts().Count;
            user.GetGoal().UpdateProgress(value);
            Console.WriteLine(user.GetGoal().GetSummary());
        }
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
}
