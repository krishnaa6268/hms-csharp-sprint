using System;

// Stores room details
public class Room
{
    public int RoomId { get; set; }
    public string Type { get; set; } // 1BHK / 2BHK / 3BHK
    public string AvailabilityDate { get; set; }
    public string Status { get; set; } // Vacant / Occupied
    public double Price { get; set; }
    public string Place { get; set; }
}
