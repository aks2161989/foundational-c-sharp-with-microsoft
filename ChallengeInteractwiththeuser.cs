using System;
using System.Collections.Generic;
using System.Text;


public class ChallengeInteractwiththeuser
{
    public ChallengeInteractwiththeuser() { }

    static void Main(String[] args)
    {
        // Ask for the user's name
        Console.Write("Enter your name: ");
        String name = Console.ReadLine();

        // Ask for the user's age
        Console.Write("Enter your age: ");
        String age = Console.ReadLine();

        // Display a personalized message that includes both pieces of information
        Console.WriteLine($"Hi {name}, you are {age} year old.");
    }

}

