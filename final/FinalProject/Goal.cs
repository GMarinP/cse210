public class Goal
{
    private int _targetValue;
    private string _goalType;
    private int _startingValue;
    private int _currentValue;
    private bool _completionMessagePending;

    public Goal(int targetValue, string goalType)
        : this(targetValue, goalType, 0)
    {
    }

    public Goal(int targetValue, string goalType, int startingValue)
        : this(targetValue, goalType, startingValue, 0)
    {
    }

    public Goal(int targetValue, string goalType, int startingValue, int currentValue)
    {
        _targetValue = targetValue;
        _goalType = goalType.Trim().ToLowerInvariant();
        _startingValue = startingValue;
        _currentValue = currentValue;
    }

    public bool IsCompleted()
    {
        return _currentValue >= _targetValue;
    }

    public void UpdateProgress(int totalValue)
    {
        bool wasCompleted = IsCompleted();
        _currentValue = Math.Max(0, totalValue - _startingValue);
        if (!wasCompleted && IsCompleted())
            _completionMessagePending = true;
    }

    public string GetSummary()
    {
        string description = _goalType switch
        {
            "miles" => "running miles this month",
            "calories" => "calories burned",
            _ => "workouts this week"
        };
        return $"Goal: {_targetValue} {description} ({_currentValue}/{_targetValue}) - " +
               (IsCompleted() ? "completed" : "in progress");
    }

    public string GetGoalType() => _goalType;

    public int GetTargetValue() => _targetValue;

    public int GetCurrentValue() => _currentValue;

    public int GetStartingValue() => _startingValue;

    public string ConsumeCompletionMessage()
    {
        if (!_completionMessagePending)
            return string.Empty;

        _completionMessagePending = false;
        return $"Congratulations! You completed your goal of {_targetValue} {GetGoalDescription()}!";
    }

    public bool HasCompletionMessagePending() => _completionMessagePending;

    public void SetCompletionMessagePending(bool pending) => _completionMessagePending = pending;

    private string GetGoalDescription() => _goalType switch
    {
        "miles" => "running miles this month",
        "calories" => "calories burned",
        _ => "workouts this week"
    };
}
