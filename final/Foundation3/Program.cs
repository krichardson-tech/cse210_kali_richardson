using System;

class Program
{
    static void Main(string[] args)
    {
    // making addresses
        Address address1 = new Address("1842 Willow Creek Lane", "Boise", "Idaho", "USA");

        Address address2 = new Address("77 Lantern Street", "Dublin", "County Dublin", "Ireland");

        Address address3 = new Address("520 Sunflower Avenue", "Austin", "Texas", "USA");

    // making different events
        Lectures lecture = new Lectures("Writing Stronger Stories", "An author explains how to develop characters and plots", new DateOnly(2027, 1, 22), new TimeOnly(11, 30), address1, "Hannah Banks", 45);

        Receptions reception = new Receptions("Volunteer Appreciation Reception", "An organization that cleans up trash thanks its volunteers with refreshments and conversation", new DateOnly(2027, 7, 6), new TimeOnly(18, 30), address2, "rsvp@steptogether.org");

        OutdoorGatherings outdoorGathering = new OutdoorGatherings("Tennis Tournament", "This event is an all inclusive tennis tournament for all skill levels.", new DateOnly(2027, 9, 12), new TimeOnly(16, 15), address3, "Cloudy but warm");

    // calling and displaying each event
        Console.WriteLine("~~~");
        Console.WriteLine($"*Event 1*\n|Standard Details|\n{lecture.StandardDetails()}\n|Full Details|\n{lecture.FullDetails()}\n|Short Description|\n{lecture.ShortDescription()}\n\n");
        Console.WriteLine($"*Event 2*\n|Standard Details|\n{reception.StandardDetails()}\n|Full Details|\n{reception.FullDetails()}\n|Short Description|\n{reception.ShortDescription()}\n\n");
        Console.WriteLine($"*Event 3*\n|Standard Details|\n{outdoorGathering.StandardDetails()}\n|Full Details|\n{outdoorGathering.FullDetails()}\n|Short Description|\n{outdoorGathering.ShortDescription()}\n\n");
        Console.WriteLine("~~~");

    }
}