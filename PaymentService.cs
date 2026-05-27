using System;

// Handles payment logic
public class PaymentService
{
    //   Returns true (success) / false (failure)
    public bool MakePayment(double amount)
    {
        Payment p = new Payment();
        p.Amount = amount;

        Console.WriteLine($"\nService Amount: ₹{amount}");
        Console.WriteLine("Select Payment Option:");
        Console.WriteLine("1. Debit Card");
        Console.WriteLine("2. Credit Card");

        int option;

        if (!int.TryParse(Console.ReadLine(), out option) || (option != 1 && option != 2))
        {
            Console.WriteLine("❌ Invalid payment option\n");
            return false;
        }

        Console.Write("Enter Card Holder Name: ");
        p.CardHolderName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(p.CardHolderName) || p.CardHolderName.Length < 6)
        {
            Console.WriteLine("❌ Name must be at least 6 characters\n");
            return false;
        }

        Console.Write("Enter Card Number: ");
        p.CardNumber = Console.ReadLine();

        if (p.CardNumber.Length != 16 || !long.TryParse(p.CardNumber, out _))
        {
            Console.WriteLine("❌ Card number must be 16 digits\n");
            return false;
        }

        Console.Write("Enter CVV: ");
        string cvvInput = Console.ReadLine();

        if (cvvInput.Length != 3 || !int.TryParse(cvvInput, out int cvv))
        {
            Console.WriteLine("❌ CVV must be 3 digits\n");
            return false;
        }

        p.CVV = cvv;

        Console.Write("Enter Expiry Date (MM/YY): ");
        p.ExpiryDate = Console.ReadLine();

       // Basic format check
if (string.IsNullOrWhiteSpace(p.ExpiryDate) ||
    p.ExpiryDate.Length != 5 ||
    !p.ExpiryDate.Contains("/"))
{
    Console.WriteLine("❌ Invalid expiry date format\n");
    return false;
}

//   Split month and year
string[] parts = p.ExpiryDate.Split('/');

if (!int.TryParse(parts[0], out int month) ||
    !int.TryParse(parts[1], out int year))
{
    Console.WriteLine("❌ Invalid expiry date\n");
    return false;
}

//   Validate month
if (month < 1 || month > 12)
{
    Console.WriteLine("❌ Invalid month\n");
    return false;
}

//   Get current date
DateTime now = DateTime.Now;
int currentMonth = now.Month;
int currentYear = now.Year % 100; // last 2 digits

//   Reject ONLY past dates (allow current month)
if (year < currentYear || 
   (year == currentYear && month < currentMonth))
{
    Console.WriteLine("❌ Card is expired\n");
    return false;
}

//   If it reaches here → valid
return true;
        Console.WriteLine("\n✅ Payment Successful!");
        return true; //   success
    }
}