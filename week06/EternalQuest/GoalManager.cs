public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        try
        {
            while (true)
            {
                DisplayPlayerInfo();
                Console.WriteLine("Menu Options:");
                Console.WriteLine("  1. Create New Goal");
                Console.WriteLine("  2. List Goals");
                Console.WriteLine("  3. Save Goals");
                Console.WriteLine("  4. Load Goals");
                Console.WriteLine("  5. Record Event");
                Console.WriteLine("  6. Quit");

                switch (ReadNumber("Select a choice from the menu: ", 1, 6))
                {
                    case 1: CreateGoal(); break;
                    case 2: ListGoalDetails(); break;
                    case 3: SaveGoals(); break;
                    case 4: LoadGoals(); break;
                    case 5: RecordEvent(); break;
                    case 6: return;
                }
            }
        }
        catch (OperationCanceledException)
        {
            // End-of-input exits cleanly, including during a partially entered goal.
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = GetLevel();
        string title = level switch
        {
            >= 10 => "Quest Master",
            >= 5 => "Pathfinder",
            >= 3 => "Explorer",
            _ => "Beginner"
        };

        Console.WriteLine($"\nYou have {_score} points. Level {level}: {title}");
        Console.WriteLine($"{500 - _score % 500} points to the next level.\n");
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet. Create a goal to get started.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        int type = ReadNumber("Which type of goal would you like to create? ", 1, 3);
        string name = ReadText("What is the name of your goal? ");
        string description = ReadText("What is a short description of it? ");
        int points = ReadNumber("How many points is this goal worth? ", 0);

        Goal goal;
        switch (type)
        {
            case 1:
                goal = new SimpleGoal(name, description, points);
                break;
            case 2:
                goal = new EternalGoal(name, description, points);
                break;
            default:
                int target = ReadNumber("How many times must this goal be accomplished? ", 1);
                int bonus = ReadNumber("What is the bonus for completing it? ", 0, int.MaxValue - points);
                goal = new ChecklistGoal(name, description, points, target, bonus);
                break;
        }

        _goals.Add(goal);
        Console.WriteLine("Goal created.");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create a goal before recording an event.");
            return;
        }

        ListGoalNames();
        int choice = ReadNumber("Which goal did you accomplish? ", 1, _goals.Count);
        Goal goal = _goals[choice - 1];
        if (goal.IsComplete())
        {
            Console.WriteLine("That goal is already complete. No additional points were awarded.");
            return;
        }

        if ((long)_score + goal.GetPointsForNextEvent() > int.MaxValue)
        {
            Console.WriteLine("This event would exceed the maximum score. Your progress has not changed.");
            return;
        }

        int previousLevel = GetLevel();
        int earned = goal.RecordEvent();
        _score += earned;
        Console.WriteLine($"Congratulations! You earned {earned} points!");
        if (GetLevel() > previousLevel)
        {
            Console.WriteLine($"Level up! You reached level {GetLevel()}!");
        }
    }

    public void SaveGoals()
    {
        string filename = ReadText("What is the filename for the goal file? ");
        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine(_score);
                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }
            }

            Console.WriteLine("Goals and score saved.");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            Console.WriteLine($"Could not save goals: {exception.Message}");
        }
    }

    public void LoadGoals()
    {
        string filename = ReadText("What is the filename for the goal file? ");
        try
        {
            string[] lines = File.ReadAllLines(filename);
            if (lines.Length == 0 || !int.TryParse(lines[0], out int score) || score < 0)
            {
                throw new FormatException("Invalid score in goal file.");
            }

            List<Goal> goals = new List<Goal>();
            foreach (string line in lines.Skip(1))
            {
                goals.Add(Goal.FromStringRepresentation(line));
            }

            // Replace current progress only after the entire file has been validated.
            _goals = goals;
            _score = score;
            Console.WriteLine("Goals and score loaded.");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
            or ArgumentException or FormatException or OverflowException)
        {
            Console.WriteLine($"Could not load goals: {exception.Message}");
        }
    }

    private int GetLevel()
    {
        return _score / 500 + 1;
    }

    private string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (input == null)
            {
                throw new OperationCanceledException();
            }

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Please enter a value.");
        }
    }

    private int ReadNumber(string prompt, int minimum, int maximum = int.MaxValue)
    {
        while (true)
        {
            string input = ReadText(prompt);
            if (int.TryParse(input, out int number) && number >= minimum && number <= maximum)
            {
                return number;
            }

            Console.WriteLine($"Please enter a whole number from {minimum} to {maximum}.");
        }
    }
}
