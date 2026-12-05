using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Mindfulness Project.");
        Console.WriteLine();

        BreathingActivity breathing = new BreathingActivity("Breathing", "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.", 0);

        ReflectionActivity reflection = new ReflectionActivity("Breathing", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.", 0);

        ListingActivity listing = new ListingActivity("Listing", "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.", 0);

        int userChoice = 0;

        while (userChoice != 4)
        {
            Console.WriteLine("Menu Options: ");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");
            userChoice = int.Parse(Console.ReadLine());
            Console.WriteLine();

            if (userChoice == 1)
            {
                breathing.Run();
                Console.WriteLine();
            }
            else if (userChoice == 2)
            {
                reflection.Run();
                Console.WriteLine();
            }

            else if (userChoice == 3)
            {
                listing.Run();
                Console.WriteLine();
            }
        }
    }
}
