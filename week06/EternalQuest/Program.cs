using System;

class Program
{
    static void Main(string[] args)
    {
        // Exceeds requirements: the player gains a level every 500 points and earns titles (Beginner, Explorer, Pathfinder, Quest Master)
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
