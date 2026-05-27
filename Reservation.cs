using System;

//   Reservation Model
public class Reservation
{
    // Unique Reservation ID
    public int ReservationId { get; set; }

    //   ADD THIS (VERY IMPORTANT)
    public string UserID { get; set; }

    // Dates
    public string CheckInDate { get; set; }
    public string CheckOutDate { get; set; }

    // Room preference
    public string RoomPreference { get; set; }

    // Customer details
    public string Name { get; set; }
    public long Contact { get; set; }

    // Extra fields for history
    public int RoomNumber { get; set; }
    public double BillAmount { get; set; }
    
public double RoomCharge { get; set; }
public double ServiceCharge { get; set; }
public double TotalAmount { get; set; }

}
