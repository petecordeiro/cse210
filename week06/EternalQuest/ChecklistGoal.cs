public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points, int target, int bonus,
        int amountCompleted = 0) : base(name, description, points)
    {
        if (target <= 0 || bonus < 0 || amountCompleted < 0 || amountCompleted > target
            || (long)points + bonus > int.MaxValue)
        {
            throw new ArgumentException("Invalid checklist target, bonus, or progress.");
        }

        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }

        int earned = GetPointsForNextEvent();
        _amountCompleted++;
        return earned;
    }

    public override int GetPointsForNextEvent()
    {
        bool earnsBonus = !IsComplete() && _amountCompleted == _target - 1;
        return base.GetPointsForNextEvent() + (earnsBonus ? _bonus : 0);
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} -- Completed {_amountCompleted}/{_target} times";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{GetSerializedDetails()},{_target},{_bonus},{_amountCompleted}";
    }
}
