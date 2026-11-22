abstract class BaseGoal
{
    protected string _name;
    protected string _description;
    protected int _points;
    protected bool _complete;
    protected string _goalType;


    public BaseGoal(string name, string description, int points, bool complete, string goalType)
    {
        _name = name;
        _description = description;
        _points = points;
        _complete = complete;
        _goalType = goalType;
    }

    public BaseGoal(string goalType)
    {
        SetName();
        SetDescription();
        SetPoints();
        _complete = false;
        _goalType = goalType;
    }

    private void SetName()
    {
        Console.Write("What is the name of your goal: ");
        _name = Console.ReadLine();
    }

    private void SetDescription()
    {
        Console.Write($"What is the descriptions of {_name} goal: ");
        _description = Console.ReadLine();
    }

    private void SetPoints()
    {
        Console.Write($"What is the points of {_name} goal: ");
        _points = int.Parse(Console.ReadLine());
    }

    public int GetPoints()
    {
        return _points;
    }

    public int MarkComplete()
    {
        _complete = true;
        return GetPoints();
    }

    public virtual string GetConsoleString()
    {
        string completeString = " ";
        if (_complete) // same as '_complete == true' 
        {
            completeString = "X";
        }

        return $"[{completeString}] {_goalType} - Goal Name: {_name} - Description: {_description} - Points: {_points}";
    }

    public virtual string GetFileSystemString()
    {
        return $"{_goalType}|{_name}|{_description}|{_points}|{_complete}";
    }

    public abstract int RecordEvent();

}