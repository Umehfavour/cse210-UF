using System;

public class BreathingActivity : Activity
{
    public BreathingActivity() : base(
        "Breathing Activity",
        "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public override void Run()
    {
        DisplayStartingMessage();

        DateTime end = DateTime.Now.AddSeconds(GetDuration());
        bool breatheIn = true;

        while (DateTime.Now < end)
        {
            if (breatheIn)
            {
                Console.Write("\nBreathe in... ");
                ShowCountDown(4);
            }
            else
            {
                Console.Write("\nBreathe out... ");
                ShowCountDown(6);
            }
            breatheIn = !breatheIn;
        }

        Console.WriteLine();
        DisplayEndingMessage();
    }
}