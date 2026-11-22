class Goals
{
    private List<BaseGoal> _goals;
    private string _filename;
    private int _totalScore;


    public Goals(List<BaseGoal> goals, string filename, int totalScore)
    {
        _goals = goals;
        _filename = filename;
        _totalScore = totalScore;
    }

    public void AddGoal(BaseGoal goal)
    {
        _goals.Add(goal);
    }

    public void LoadGoals()
    {
        ObtainFileName();

        string[] lines = File.ReadAllLines(_filename);
        _totalScore = int.Parse(lines[0]);
        _goals.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split("|");

            if (parts[0] == "Simple Goal")
            {
                SimpleGoal goal = new SimpleGoal(
                    parts[1],
                    parts[2],
                    int.Parse(parts[3]),
                    bool.Parse(parts[4])
                );

                _goals.Add(goal);
            }
            else if  (parts[0] == "Eternal Goal")
            {
                EternalGoal goal = new EternalGoal(
                    parts[1],
                    parts[2],
                    int.Parse(parts[3]),
                    bool.Parse(parts[5]),
                    int.Parse(parts[4])
                );

                _goals.Add(goal);
            }
            else if (parts[0] == "Checklist Goal")
            {
                ChecklistGoal goal = new ChecklistGoal(
                    parts[1],
                    parts[2],
                    int.Parse(parts[3]),
                    bool.Parse(parts[7]),
                    int.Parse(parts[4]),
                    int.Parse(parts[5]),
                    int.Parse(parts[6])
                );

                _goals.Add(goal);
            }
        }
    }

    public void SaveGoals()
    {
        ObtainFileName();

        List<string> lines = new List<string>();
        lines.Add(_totalScore.ToString());

        foreach (BaseGoal goal in _goals)
        {
            lines.Add(goal.GetFileSystemString());
        }

        File.WriteAllLines(_filename, lines);
    }

    public void DisplayGoals()
    {
        Console.WriteLine("Here are your goals:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}) {_goals[i].GetConsoleString()}");
        }
    }

    public void DisplayScore()
    {
        Console.WriteLine($"You have a total of {_totalScore} points.");
    }

    public void RecordEvent()
    {
        DisplayGoals();

        Console.Write("Which goal did you complete? ");
        int choice = int.Parse(Console.ReadLine()) - 1;

        int earnedPoints = _goals[choice].RecordEvent();

        _totalScore += earnedPoints;
    }

    private void ObtainFileName()
    {
        Console.Write("What would you like this file to be called: ");
        _filename = Console.ReadLine();
    }
}