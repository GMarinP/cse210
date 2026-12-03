public class User
{
    private string name;
    private int age;
    private double weight;
    private Goal goal;

    public User(string name, int age, double weight)
    {
        this.name = name;
        this.age = age;
        this.weight = weight;
    }

    public void SetGoal()
    {
        Console.Write("Goal type (workouts/calories): ");
        string goalType = Console.ReadLine() ?? "workouts";
        int targetValue = ReadInt("Target value: ");
        goal = new Goal(targetValue, goalType);
        Console.WriteLine("Goal saved.");
    }

    public void ViewProgress()
    {
        Console.WriteLine($"{name}, age {age}, weight {weight:0.0}.");
        Console.WriteLine(goal == null ? "No goal has been set." : goal.GetSummary());
    }

    public Goal GetGoal() => goal;

    public string GetName() => name;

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
