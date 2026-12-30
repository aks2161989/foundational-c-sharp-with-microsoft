using System;
using System.Globalization;
public class Class3
{
	public Class3()
	{
	}
	public static void Main(String[] args)
	{
        decimal earlierBillTotal = 0.00m;
        for (int i = 0; i < 2; i++)
        {
            // Collect the bill amount and tip percentage
            Console.WriteLine("Enter your bill details:\n");
            Console.Write("Bill amount: ");
            decimal billAmount = Convert.ToDecimal(Console.ReadLine());
            Console.Write("Tip percentage: ");
            decimal tipPercentage = Convert.ToDecimal(Console.ReadLine());


            // Display the entered values
            Console.WriteLine("Bill Details:");
            Console.WriteLine($"Bill amount: {billAmount.ToString("C2", CultureInfo.GetCultureInfo("en-US"))}");
            Console.WriteLine($"Tip percentage: {tipPercentage}%");

            // Calculate the tip and total
            decimal tipAmount = billAmount * (tipPercentage / 100);
            decimal roundedTipAmount = Math.Round(tipAmount, 2);
            decimal totalAmount = billAmount + roundedTipAmount;

            // Display the results
            Console.WriteLine($"Tip amount: {roundedTipAmount.ToString("C2", CultureInfo.GetCultureInfo("en-US"))}");
            Console.WriteLine($"Total amount: {totalAmount.ToString("C2", CultureInfo.GetCultureInfo("en-US"))}");
            if (earlierBillTotal != 0.00m)
            {
                Console.WriteLine($"The higher total is: {Math.Max(totalAmount, earlierBillTotal).ToString("C2", CultureInfo.GetCultureInfo("en-US"))}");
            }
            earlierBillTotal = totalAmount;
        }
    }
}
