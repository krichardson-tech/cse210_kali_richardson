class Running : Activity
{
    private double _distance;

    public Running(DateOnly date, int minutes, double distance) : base(date, minutes)
    {
        _distance = distance;
    }

    public override double GetDistance()
    {
        return _distance;
    }

    public override double GetSpeed()
    {
        return _distance / GetTime() * 60;
    }

    public override double GetPace()
    {
        return GetTime() / _distance;
    }

    public override string GetActivityName()
    {
        return "Running Activity";
    }

}