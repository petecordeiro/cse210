public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing", "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();
        int remainingSeconds = GetDuration();

        while (remainingSeconds > 0)
        {
            Console.Write("Breathe in... ");
            int seconds = Math.Min(4, remainingSeconds);
            ShowCountDown(seconds);
            remainingSeconds -= seconds;
            Console.WriteLine();

            if (remainingSeconds > 0)
            {
                Console.Write("Breathe out... ");
                seconds = Math.Min(6, remainingSeconds);
                ShowCountDown(seconds);
                remainingSeconds -= seconds;
                Console.WriteLine();
            }
        }

        DisplayEndingMessage();
    }
}
