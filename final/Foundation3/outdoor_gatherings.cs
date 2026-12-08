class OutdoorGatherings : Event
{
    private string _weather;

    public OutdoorGatherings(string title, string description, DateOnly date, TimeOnly time, Address address, string weather) : base(title, description, date, time, address)
    {
        _weather = weather;
    }

    public override string FullDetails()
    {
        return $"{StandardDetails()} \n---\n Weather Forcast: {_weather}";
    }

    public override string ShortDescription()
    {
        return $"Outdoor Gathering: {TinyDetails()}";
    }
    
}