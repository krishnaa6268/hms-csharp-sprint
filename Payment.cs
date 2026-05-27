using System;

// Stores payment details
public class Payment
{
    public string CardHolderName { get; set; }
    public string CardNumber { get; set; }
    public int CVV { get; set; }
    public string ExpiryDate { get; set; }
    public double Amount { get; set; }
}
