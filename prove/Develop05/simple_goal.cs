class SimpleGoal : BaseGoal
{

    public SimpleGoal(string name, string description, int points, bool complete) : base (name, description, points, complete, "Simple Goal")
    {
    }

    public SimpleGoal() : base("Simple Goal")
    {
    }

    public override int RecordEvent()
    {
        if (!_complete) //if _complete is not true
        {
            _complete = true;
            return _points;
        }

        return 0;
    }
}