class SwimmingPoolLaps : Activity
{
    private int _laps;

    public SwimmingPoolLaps(DateOnly date, int minutes, int laps) : base(date, minutes)
    {
        _laps = laps;
    }

    public override double GetDistance()
    {
        return _laps * 50 / 1000.0 * 0.62;
    }

    public override double GetSpeed()
    {
        return GetDistance() / GetTime() * 60;
    }

    public override double GetPace()
    {
        return GetTime() / GetDistance();
    }

    public override string GetActivityName()
    {
        return "Swimming Pool Lap Activity";
    }

}