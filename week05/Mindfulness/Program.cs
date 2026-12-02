using System;
using System.Collections.Generic;
using System.IO;

// EXCEEDING REQUIREMENTS:
// 1. Prompts and questions in the Reflection and Listing activities are never repeated
//    until every one has been used once in the session (see Activity.GetUnusedRandom).
// 2. The program keeps a log of how many times each activity was completed, shows it from
//    the menu, and saves/loads it from activity_log.txt between sessions.

class Program
{
    private const string LogFile = "activity_log.txt";

    static void Main(string[] args)
    {
        Dictionary<string, int> log = LoadLog();
        string choice = "";

        while (choice != "5")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. View activity log");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            Activity activity = null;
            if (choice == "1") activity = new BreathingActivity();
            else if (choice == "2") activity = new ReflectingActivity();
            else if (choice == "3") activity = new ListingActivity();
            else if (choice == "4")
            {
                ShowLog(log);
            }

            if (activity != null)
            {
                activity.Run();
                string name = activity.GetName();
                log[name] = log.ContainsKey(name) ? log[name] + 1 : 1;
                SaveLog(log);
            }
        }
    }

    static void ShowLog(Dictionary<string, int> log)
    {
        Console.Clear();
        Console.WriteLine("Activity log:\n");
        if (log.Count == 0)
        {
            Console.WriteLine("No activities completed yet.");
        }
        foreach (var entry in log)
        {
            Console.WriteLine($"  {entry.Key}: {entry.Value} time(s)");
        }
        Console.WriteLine("\nPress enter to return to the menu.");
        Console.ReadLine();
    }

    static Dictionary<string, int> LoadLog()
    {
        Dictionary<string, int> log = new Dictionary<string, int>();
        if (File.Exists(LogFile))
        {
            foreach (string line in File.ReadAllLines(LogFile))
            {
                string[] parts = line.Split('|');
                if (parts.Length == 2 && int.TryParse(parts[1], out int count))
                {
                    log[parts[0]] = count;
                }
            }
        }
        return log;
    }

    static void SaveLog(Dictionary<string, int> log)
    {
        List<string> lines = new List<string>();
        foreach (var entry in log)
        {
            lines.Add($"{entry.Key}|{entry.Value}");
        }
        File.WriteAllLines(LogFile, lines);
    }
}