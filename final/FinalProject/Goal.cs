public class Goal
{
    private int targetValue;
    private string goalType;

    public Goal(int targetValue, string goalType)
    {
        this.targetValue = targetValue;
        this.goalType = goalType;
    }

    public bool IsCompleted()
    {
        return false;
    }
}
