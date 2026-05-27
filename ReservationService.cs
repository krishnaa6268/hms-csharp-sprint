using System;
using System.Collections.Generic;
using System.Linq;

//   Handles reservation operations
public class ReservationService
{
    private List<Reservation> reservations = new List<Reservation>();
    private int counter = 1; // auto increment ID

    //   ADD RESERVATION
    public void AddReservation()
    {
        Reservation res = new Reservation();

        // Auto generate ID
        res.ReservationId = counter++;

        Console.Write("Enter User ID: ");
        res.UserID = Console.ReadLine()?.Trim();

        Console.Write("Enter Check-In Date: ");
        res.CheckInDate = Console.ReadLine();

        Console.Write("Enter Check-Out Date: ");
        res.CheckOutDate = Console.ReadLine();

        Console.Write("Room Preference (Single/Double): ");
        res.RoomPreference = Console.ReadLine();

        Console.Write("Enter Name: ");
        res.Name = Console.ReadLine();

        Console.Write("Enter Contact: ");
        res.Contact = Convert.ToInt64(Console.ReadLine());

        //   Room number
        res.RoomNumber = new Random().Next(100, 500);

        //       GENERATE BILL ONLY ONCE (FIXED)
        int basePrice = new Random().Next(2000, 5000);
        int days = new Random().Next(1, 5);

        res.RoomCharge = basePrice * days;

        double foodCharges = new Random().Next(500, 1500);
        double cleaningCharges = new Random().Next(200, 800);

        res.ServiceCharge = foodCharges + cleaningCharges;
        res.TotalAmount = res.RoomCharge + res.ServiceCharge;

        //   (Optional display)
        res.BillAmount = res.TotalAmount;

        //   Save
        reservations.Add(res);

        Console.WriteLine("\n  Reservation Successful");
        Console.WriteLine($"Reservation ID : {res.ReservationId}");
        Console.WriteLine($"Total Bill     : ₹{res.TotalAmount}\n");
    }

    //   UPDATE RESERVATION
    public void UpdateReservation()
    {
        Console.Write("Enter Reservation ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        var res = reservations.FirstOrDefault(r => r.ReservationId == id);

        if (res != null)
        {
            Console.Write("Enter New Name: ");
            res.Name = Console.ReadLine();

            Console.WriteLine("  User details are updated successfully\n");
        }
        else
        {
            Console.WriteLine("❌ Reservation not found\n");
        }
    }

    //   DELETE RESERVATION
    public void DeleteReservation()
    {
        Console.Write("Enter Reservation ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        var res = reservations.FirstOrDefault(r => r.ReservationId == id);

        if (res != null)
        {
            reservations.Remove(res);
            Console.WriteLine("  User details are deleted\n");
        }
        else
        {
            Console.WriteLine("❌ Reservation not found\n");
        }
    }

    //   VIEW ALL BOOKINGS
    public void ViewBookingHistory()
    {
        Console.WriteLine("\n--- Booking History ---");

        if (reservations.Count == 0)
        {
            Console.WriteLine("No bookings found\n");
            return;
        }

        foreach (var r in reservations)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Reservation ID : {r.ReservationId}");
            Console.WriteLine($"User ID        : {r.UserID}");
            Console.WriteLine($"Name           : {r.Name}");
            Console.WriteLine($"CheckIn        : {r.CheckInDate}");
            Console.WriteLine($"CheckOut       : {r.CheckOutDate}");
            Console.WriteLine($"Room           : {r.RoomNumber}");
            Console.WriteLine($"Total Bill     : ₹{r.TotalAmount}");
        }

        Console.WriteLine("--------------------------------\n");
    }

    //   VIEW BY USER ID
    public void ViewBookingHistoryByUserId()
    {
        Console.Write("Enter User ID: ");
        string userId = Console.ReadLine()?.Trim();

        var userReservations = reservations
            .Where(r => r.UserID != null && r.UserID == userId)
            .ToList();

        Console.WriteLine($"\n====== BOOKING HISTORY FOR USER: {userId} ======");

        if (userReservations.Count == 0)
        {
            Console.WriteLine("No booking history found for this user.\n");
            return;
        }

        foreach (var r in userReservations)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Reservation ID : {r.ReservationId}");
            Console.WriteLine($"Check-In Date  : {r.CheckInDate}");
            Console.WriteLine($"Check-Out Date : {r.CheckOutDate}");
            Console.WriteLine($"Room Number    : {r.RoomNumber}");
            Console.WriteLine($"Total Bill     : ₹{r.TotalAmount}");
        }

        Console.WriteLine("--------------------------------\n");
    }

    //       USED BY BILLING SERVICE
    public Reservation GetReservationById(int id)
    {
        return reservations.FirstOrDefault(r => r.ReservationId == id);
    }
}