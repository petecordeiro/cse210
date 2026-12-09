using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>
        {
            new Running(new DateTime(2026, 12, 8), 30, 5),
            new Cycling(new DateTime(2026, 12, 8), 45, 20),
            new Swimming(new DateTime(2026, 12, 8), 30, 20)
        };

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
