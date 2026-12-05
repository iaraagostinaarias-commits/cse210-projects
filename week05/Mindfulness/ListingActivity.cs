public class ListingActivity : Activity
{
    // private int _count;
    private List<string> _prompts = new List<string>();

    public ListingActivity(string name, string description, int duration) : base(name, description, duration)
    { }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine("List as many responses you can to the following prompt: ");
        Console.WriteLine(GetRandomPrompt());

        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.WriteLine();
        Console.Write("> ");
        Console.ReadLine();

        Console.WriteLine();
        DisplayEndingMessage();

        // Console.WriteLine($"You listed {_count} items!");
    }

    public string GetRandomPrompt()
    {
        _prompts.Add("Who are people that you appreciate?");
        _prompts.Add("What are personal strengths of yours?");
        _prompts.Add("Who are people that you have helped this week?");
        _prompts.Add("When have you felt the Holy Ghost this month?");
        _prompts.Add("Who are some of your personal heroes?");

        Random randomPrompt = new Random();
        int r = randomPrompt.Next(_prompts.Count);
        string prompt = _prompts[r];
        return "-- " + prompt + " --";
    }

    // public List<string> GetListFromUser()
    // { }
}
