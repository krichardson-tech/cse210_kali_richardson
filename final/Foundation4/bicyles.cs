class StationaryBicycles : Activity
{
    private double _speed;

    public StationaryBicycles(DateOnly date, int minutes, double speed) : base(date, minutes)
    {
        _speed = speed;
    }

    public override double GetDistance()
    {
        return _speed * GetTime() / 60;
    }

    public override double GetSpeed()
    {
        return _speed;
    }

    public override double GetPace()
    {
        return 60 / _speed;
    }

    public override string GetActivityName()
    {
        return "Stationary Bicycle Activity";
    }

}