public class BreathingActivity : Activity
{
    public BreathingActivity(string name, string description, int duration) : base(name, description, duration)
    { }

    public void Run()
    {
        int countDown = 4;
        DisplayStartingMessage();

        Console.Write($"Breathe in... ");
        ShowCountDown(countDown);
        Console.WriteLine();
        Console.WriteLine();

        Console.Write($"Now breathe out... ");
        ShowCountDown(countDown);
        Console.WriteLine();

        Console.WriteLine();
        DisplayEndingMessage();
    }
}
// need a loop to run as long as the seconds are choosed