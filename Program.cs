using System;
using System.Collections;
using System.Collections.Generic;

internal class Program
{
    private static void Main(string[] args)
    {
        HashSet<string> ids = new HashSet<string>();
        Hashtable names = new Hashtable();
        Dictionary<string, int> scores = new Dictionary<string, int>();

        string choice;

        Console.WriteLine("================================================");
        Console.WriteLine("      TOURNAMENT RANKING MANAGEMENT SYSTEM      ");
        Console.WriteLine("================================================");
        Console.WriteLine();
        Console.WriteLine("[1] REGISTER PARTICIPANT");
        Console.WriteLine("[2] SEARCH PARTICIPANT");
        Console.WriteLine("[3] DISPLAY ALL PARTICIPANTS");
        Console.WriteLine("[4] DISPLAY TOP SCORER");
        Console.WriteLine("[5] EXIT");
        Console.WriteLine();

        do
        {
            Console.Write("Enter choice: ");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter Participant ID: ");
                    string id = Console.ReadLine();

                    if (ids.Contains(id))
                    {
                        Console.WriteLine("ID already exists");
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.Write("Enter Participant Name: ");
                        string name = Console.ReadLine();

                        Console.Write("Enter Score: ");
                        int score = Convert.ToInt32(Console.ReadLine());

                        ids.Add(id);
                        names.Add(id, name);
                        scores.Add(id, score);

                        Console.WriteLine();
                        Console.WriteLine("Participant successfully registered!");
                        Console.WriteLine();
                    }
                    break;

                case "2":
                    Console.Write("Enter Participant ID: ");
                    id = Console.ReadLine();

                    if (names.ContainsKey(id))
                    {
                        Console.WriteLine("PARTICIPANT FOUND!");
                        Console.WriteLine();
                        Console.WriteLine($"ID: {id}");
                        Console.WriteLine($"Name: {names[id]}");
                        Console.WriteLine($"Score: {scores[id]}");
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine("Participant not found.");
                        Console.WriteLine();
                    }
                    break;

                case "3":
                    if (scores.Count == 0)
                    {
                        Console.WriteLine("No data yet.");
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine("REGISTERED PARTICIPANTS:");
                        Console.WriteLine();
                        Console.WriteLine("ID - NAME - SCORE");
                        foreach (KeyValuePair<string, int> item in scores)
                        {
                            Console.WriteLine($"{item.Key} - {names[item.Key]} - {item.Value}");
                        }
                        Console.WriteLine($"Total Participants: {scores.Count}");
                        Console.WriteLine();
                    }
                    break;

                case "4":
                    if (scores.Count == 0)
                    {
                        Console.WriteLine("No data yet.");
                        Console.WriteLine();
                    }
                    else
                    {
                        int highest = 0;

                        foreach (KeyValuePair<string, int> item in scores)
                        {
                            if (item.Value > highest)
                            {
                                highest = item.Value;
                            }
                        }
                        Console.WriteLine("===== TOURNAMENT TOP SCORER =====");
                        Console.WriteLine();
                        Console.WriteLine("ID - NAME - SCORE");
                        foreach (KeyValuePair<string, int> item in scores)
                        {
                            if (item.Value == highest)
                            {
                                Console.WriteLine($"{item.Key} - {names[item.Key]} - {item.Value}");
                            }
                        }
                        Console.WriteLine();
                    }
                    break;

                case "5":
                    Console.WriteLine("Thank you.");
                    Console.WriteLine();
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    Console.WriteLine();
                    break;
            }
        } while (choice != "5");

        Console.ReadKey();
    }
}
