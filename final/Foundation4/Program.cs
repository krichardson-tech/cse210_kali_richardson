using System;
using System.Dynamic;

class Program
{
    static void Main(string[] args)
    {
    // creating the activities
        Activity activity1 = new Running(new DateOnly(2027, 9, 10), 60, 2.5);
        Activity activity2 = new StationaryBicycles(new DateOnly(2027, 6, 16), 120, 8);
        Activity activity3 = new SwimmingPoolLaps(new DateOnly(2027, 12, 4), 30, 4);

    // putting the activities in a list
        List<Activity> activities = new List<Activity>();
        activities.Add(activity1);
        activities.Add(activity2);
        activities.Add(activity3);

    // call getsummary for each item in the list and display it
        Console.WriteLine("~~~");
        foreach (Activity activity in activities)
        {
            Console.WriteLine($"{activity.GetSummary()}\n");
        }
        Console.WriteLine("~~~");

    }
}