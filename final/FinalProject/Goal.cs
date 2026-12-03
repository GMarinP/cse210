public class Goal
{
    private int targetValue;
    private string goalType;
    private int currentValue;

    public Goal(int targetValue, string goalType)
    {
        this.targetValue = targetValue;
        this.goalType = goalType;
        currentValue = 0;
    }

    public bool IsCompleted()
    {
        return currentValue >= targetValue;
    }

    public void UpdateProgress(int value)
    {
        currentValue = value;
    }

    public string GetSummary()
    {
        return $"Goal: {goalType} ({currentValue}/{targetValue}) - " +
               (IsCompleted() ? "completed" : "in progress");
    }

    public string GetGoalType() => goalType;
}
