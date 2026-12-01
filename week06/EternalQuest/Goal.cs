public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string name, string description, int points)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Goals need a name and description.");
        }

        if (points < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(points));
        }

        _shortName = name;
        _description = description;
        _points = points;
    }

    public string GetName()
    {
        return _shortName;
    }

    public virtual int GetPointsForNextEvent()
    {
        return IsComplete() ? 0 : _points;
    }

    public abstract int RecordEvent();
    public abstract bool IsComplete();
    public abstract string GetStringRepresentation();

    public virtual string GetDetailsString()
    {
        string checkbox = IsComplete() ? "X" : " ";
        return $"[{checkbox}] {_shortName} ({_description})";
    }

    protected string GetSerializedDetails()
    {
        // Escape separators so commas, colons, and other text survive saving/loading.
        return $"{Uri.EscapeDataString(_shortName)},{Uri.EscapeDataString(_description)},{_points}";
    }

    public static Goal FromStringRepresentation(string line)
    {
        string[] record = line.Split(':', 2);
        if (record.Length != 2)
        {
            throw new FormatException("Invalid goal record.");
        }

        string[] fields = record[1].Split(',');
        int expectedCount = record[0] switch
        {
            "SimpleGoal" => 4,
            "EternalGoal" => 3,
            "ChecklistGoal" => 6,
            _ => throw new FormatException("Unknown goal type.")
        };

        if (fields.Length != expectedCount)
        {
            throw new FormatException("Invalid goal fields.");
        }

        string name = Uri.UnescapeDataString(fields[0]);
        string description = Uri.UnescapeDataString(fields[1]);
        int points = int.Parse(fields[2]);

        return record[0] switch
        {
            "SimpleGoal" => new SimpleGoal(name, description, points, bool.Parse(fields[3])),
            "EternalGoal" => new EternalGoal(name, description, points),
            _ => new ChecklistGoal(name, description, points,
                int.Parse(fields[3]), int.Parse(fields[4]), int.Parse(fields[5]))
        };
    }
}
