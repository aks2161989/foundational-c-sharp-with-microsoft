using System;

public class Class1
{
	public Class1()
	{
	}

	public static void Main(String[] args)
	{
		// Display a welcome message
		Console.WriteLine("Welcome to the greeting program!");

		// Ask for the user's name
		Console.Write("Enter your name: ");
		String name = Console.ReadLine();

		// Display a personalized greeting
		Console.WriteLine($"Hello {name}, its great to meet you");
    }
}
