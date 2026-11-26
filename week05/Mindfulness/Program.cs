using System;

class Program
{
    static void Main(string[] args)
    {
        // Exceeds requirements: reflection questions do not repeat until every
        // question has been shown once in the current activity session.
        BreathingActivity breathing = new BreathingActivity();
        ReflectingActivity reflecting = new ReflectingActivity();
        ListingActivity listing = new ListingActivity();

        while (true)
        {
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            switch (Console.ReadLine())
            {
                case "1":
                    breathing.Run();
                    break;
                case "2":
                    reflecting.Run();
                    break;
                case "3":
                    listing.Run();
                    break;
                case "4":
                case null:
                    return;
                default:
                    Console.WriteLine("\nPlease choose a number from 1 to 4.\n");
                    break;
            }
        }
    }
}
