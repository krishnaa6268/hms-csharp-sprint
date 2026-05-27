using System;

//   This class stores billing details for checkout
public class Billing
{
    // Reservation ID for which billing is generated
    public int ReservationId { get; set; }

    // Total room charges
    public double RoomCharge { get; set; }

    // Additional service charges (food, cleaning, etc.)
    public double ServiceCharge { get; set; }

    // Final total bill (RoomCharge + ServiceCharge)
    public double TotalAmount { get; set; }
}
