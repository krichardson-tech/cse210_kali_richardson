class EternalGoal : BaseGoal
{
    private int _numberOfCompletions;

    public EternalGoal(string name, string description, int points, bool complete, int completion) : base (name, description, points, complete, "Eternal Goal")
    {
        _numberOfCompletions = completion;
    }

    public EternalGoal() : base("Eternal Goal")
    {
    }

    public override int RecordEvent()
    {
        _numberOfCompletions++; //++ means add 1
        return _points;
    }

    
    public override string GetConsoleString()
    {
        return $"[ ] {_goalType} - Goal Name: {_name} - Description: {_description} - Points: {_points} - Completion Amount: {_numberOfCompletions}";
    }

    public override string GetFileSystemString()
    {
        return $"{_goalType}|{_name}|{_description}|{_points}|{_numberOfCompletions}|{_complete}";
    }
}