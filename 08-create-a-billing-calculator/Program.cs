// Bring in the Billing namespace
using BC = Billing.Calculator;

class BillingCalculator
{

    public BillingCalculator() { }


    public static void Main(String[] args)
    {


        // Set up the order
        double subTotal = 49.99;

        // Calculate tax and total
        double tax = BC.calculateTax(subTotal);
        double total = BC.calculatTotal(subTotal, tax);

        double outOfStateSubtotal = 80.00;
        double outOfStateTax = BC.calculateTax(outOfStateSubtotal, taxRate: 0.05);
        double outOfStateTotal = BC.calculatTotal(outOfStateSubtotal, outOfStateTax);

        // Print the receipt
        Console.WriteLine($"Subtotal: {subTotal:C}");
        Console.WriteLine($"Tax: {tax:C}");
        Console.WriteLine($"Total: {total:C}");

        Console.WriteLine($"\nOut-of-state subtotal: {outOfStateSubtotal:C}");
        Console.WriteLine($"Out-of-state tax: {outOfStateTax:C}");
        Console.WriteLine($"Out-of-state total: {outOfStateTotal:C}");
    }
}