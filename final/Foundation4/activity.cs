class Activity
{
    private DateOnly _date;
    private int _minutes;

    public Activity(DateOnly date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    public virtual double GetDistance()
    {
        return 0;
    }

    public virtual double GetSpeed()
    {
        return 0;
    }

    public virtual double GetPace()
    {
        return 0;
    }

    public virtual string GetActivityName()
    {
        return "Activity";
    }

    public int GetTime()
    {
        return _minutes;
    }

    public string GetSummary()
    {
        return $"{_date.ToString("dd MMM yyyy")} {GetActivityName()} ({_minutes} min)- Distance {GetDistance():F1} miles, Speed: {GetSpeed():F1} mph, Pace: {GetPace():F1} min per mile";
    }

}