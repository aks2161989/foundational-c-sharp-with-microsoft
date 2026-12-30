using System;

public class Class4
{
	public Class4()
	{
	}
	public static void Main(String[] args)
	{
		// Store a Fahrenheit temperature
		double fahrenheit;
		Console.Write("Enter the tem[erature in fahrenheit: ");
		string fahrenheitStr = Console.ReadLine();
		while(!double.TryParse(fahrenheitStr, out fahrenheit))
		{
			Console.Write("please enter a valid fahrenheit value: ");
			fahrenheitStr = Console.ReadLine();
		}


		// Convert it to Celsius
		double celsius = (fahrenheit - 32) * 5 / 9;

		// Display the result
		Console.WriteLine($"The temperature is {fahrenheit:F2}°F or {celsius:F2}°C");
    }
}
