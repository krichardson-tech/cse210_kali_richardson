class Lectures : Event
{
    private string _speaker;
    private int _capacity;

    public Lectures(string title, string description, DateOnly date, TimeOnly time, Address address, string speaker, int capacity) : base(title, description, date, time, address)
    {
        _speaker = speaker;
        _capacity = capacity;
    }

    public override string FullDetails()
    {
        return $"*Lecture* {StandardDetails()}\nSpeaker: {_speaker} - capacity: {_capacity}";
    }

    public override string ShortDescription()
    {
        return $"Lecture: {TinyDetails()}\n\n";
    }

}