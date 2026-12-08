class Receptions : Event
{
    private string _rsvpEmail;

    public Receptions(string title, string description, DateOnly date, TimeOnly time, Address address, string rsvpEmail) : base(title, description, date, time, address)
    {
        _rsvpEmail = rsvpEmail;
    }

    public override string FullDetails()
    {
        return $"*Reception* {StandardDetails()}\nRSVP at {_rsvpEmail}";
    }

    public override string ShortDescription()
    {
        return $"Reception: {TinyDetails()}\n\n";
    }

}