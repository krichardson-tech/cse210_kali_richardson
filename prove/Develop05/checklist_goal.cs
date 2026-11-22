class ChecklistGoal : BaseGoal
{
    private int _numberOfCompletions;
    private int _maxGoals;
    private int _bonusPoints;

    public ChecklistGoal(string name, string description, int points, bool complete, int completion, int maxGoals, int bonus) : base (name, description, points, complete, "Checklist Goal")
    {
        _numberOfCompletions = completion;
        _maxGoals = maxGoals;
        _bonusPoints = bonus;
    }

    public ChecklistGoal() : base("Checklist Goal")
    {
        ObtainMaxGoals();
        ObtainBonusPoints();
    }

    public override int RecordEvent()
    {
        if (_complete)
        {
            return 0;
        }

        _numberOfCompletions++; //++ means plus 1

        if (_numberOfCompletions >= _maxGoals)
        {
            _complete = true;
            return _points + _bonusPoints;
        }

        return _points;
    }

    
    public override string GetConsoleString()
    {
        string completeString = " ";
        if (_complete) // same as '_complete == true' 
        {
            completeString = "X";
        }

        return $"[{completeString}] {_goalType} - Goal Name: {_name} - Description: {_description} - Points: {_points} - Completion Amount: {_numberOfCompletions}/{_maxGoals} - Bonus Points: {_bonusPoints}";
    }

    public override string GetFileSystemString()
    {
        return $"{_goalType}|{_name}|{_description}|{_points}|{_numberOfCompletions}|{_maxGoals}|{_bonusPoints}|{_complete}";
    }

    private void ObtainMaxGoals()
    {
        Console.Write("How many times would you like this goal to be completed: ");
        _maxGoals = int.Parse(Console.ReadLine());
    }

    private void ObtainBonusPoints()
    {
        Console.Write("What would you like the bonus point amount to be: ");
        _bonusPoints = int.Parse(Console.ReadLine());
    }
}