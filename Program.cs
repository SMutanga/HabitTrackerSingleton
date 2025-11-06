using System;
using System.Collections.Generic;

public class Habit
{
    public string Name { get; }
    public int TimesCompleted { get; private set; }

    public Habit(string name)
    {
        Name = name;
        TimesCompleted = 0;
    }

    public void MarkCompleted()
    {
        TimesCompleted++;
        Console.WriteLine($"{Name} marked as done! Total: {TimesCompleted}");
    }

    public void ShowProgress()
    {
        Console.WriteLine($"{Name} - Completed {TimesCompleted} times");
    }
}

public sealed class HabitTracker
{
    private static HabitTracker _instance = null;
    private static readonly object _lock = new object();
    private List<Habit> habits = new List<Habit>();

    private HabitTracker()
    {
        habits.Add(new Habit("Read"));
        habits.Add(new Habit("Take Vitamins"));
        habits.Add(new Habit("Exercise"));
        habits.Add(new Habit("Stretch"));
    }

    public static HabitTracker Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new HabitTracker();
                }
            }
            return _instance;
        }
    }

    public void AddHabit(string name)
    {
        habits.Add(new Habit(name));
        Console.WriteLine($"Habit '{name}' added!");
    }

    public void MarkHabitDone(string name)
    {
        var habit = habits.Find(h => h.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (habit != null)
            habit.MarkCompleted();
        else
            Console.WriteLine($"Habit '{name}' not found!");
    }

    public void ShowAllHabits()
    {
        Console.WriteLine("\n=== Habit Progress ===");
        foreach (var habit in habits)
            habit.ShowProgress();
    }
}

class Program
{
    static void Main(string[] args)
    {
        var tracker = HabitTracker.Instance;

        Console.WriteLine("Welcome to your Habit Tracker!");
        Console.WriteLine("Your current habits: Read, Take Vitamins, Exercise, Stretch");

        while (true)
        {
            Console.WriteLine("\n1. Add Habit\n2. Mark Done\n3. View Progress\n4. Exit");
            Console.Write("Choose: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter habit name: ");
                    tracker.AddHabit(Console.ReadLine());
                    break;

                case "2":
                    Console.Write("Enter habit name to mark done: ");
                    tracker.MarkHabitDone(Console.ReadLine());
                    break;

                case "3":
                    tracker.ShowAllHabits();
                    break;

                case "4":
                    Console.WriteLine("Goodbye!");
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }
}

