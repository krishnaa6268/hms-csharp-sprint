using System;
using System.Collections.Generic;
using System.Linq;

//   Handles Booking Services (Admin)
public class BookingService
{
    private List<Booking> bookings = new List<Booking>();
    private int counter = 1;

    //   Add Booking
    public void AddBooking()
    {
        Booking b = new Booking();

        b.BookingID = counter++;

        //   Room Type Validation
        Console.Write("Enter Room Type (1BHK / 2BHK / 3BHK): ");
        string roomType = Console.ReadLine()?.Trim().ToUpper();

        if (roomType != "1BHK" && roomType != "2BHK" && roomType != "3BHK")
        {
            Console.WriteLine("❌ Invalid Room Type. Use 1BHK / 2BHK / 3BHK\n");
            return; // go back
        }

        b.RoomTypeSelection = roomType;

        Console.Write("Enter Booking Details: ");
        b.BookingDetails = Console.ReadLine();

        //   Price Validation
        Console.Write("Enter Price: ");
        double price;

        if (!double.TryParse(Console.ReadLine(), out price) || price <= 0)
        {
            Console.WriteLine("❌ Invalid Price\n");
            return;
        }

        b.Price = price;

        bookings.Add(b);

        Console.WriteLine("  Successfully registered Booking\n");
    }

    //   Update Booking
    public void UpdateBooking()
    {
        Console.Write("Enter Booking ID: ");
        int id;

        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("❌ Invalid Booking ID\n");
            return;
        }

        var booking = bookings.FirstOrDefault(b => b.BookingID == id);

        if (booking != null)
        {
            Console.Write("Enter New Room Type (1BHK / 2BHK / 3BHK): ");
            string roomType = Console.ReadLine()?.Trim().ToUpper();

            if (roomType != "1BHK" && roomType != "2BHK" && roomType != "3BHK")
            {
                Console.WriteLine("❌ Invalid Room Type\n");
                return;
            }

            booking.RoomTypeSelection = roomType;

            Console.WriteLine("  Booking details are updated\n");
        }
        else
        {
            Console.WriteLine("❌ Booking not found\n");
        }
    }

    //   Delete Booking
    public void DeleteBooking()
    {
        Console.Write("Enter Booking ID: ");
        int id;

        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("❌ Invalid Booking ID\n");
            return;
        }

        var booking = bookings.FirstOrDefault(b => b.BookingID == id);

        if (booking != null)
        {
            bookings.Remove(booking);
            Console.WriteLine("  Booking details are deleted\n");
        }
        else
        {
            Console.WriteLine("❌ Booking not found\n");
        }
    }

    //   Booking Menu
    public void BookingMenu()
    {
        while (true)
        {
            Console.WriteLine("\n--- Booking Services ---");
            Console.WriteLine("1. Add Booking");
            Console.WriteLine("2. Update Booking");
            Console.WriteLine("3. Delete Booking");
            Console.WriteLine("4. Back");

            Console.Write("Choose option: ");
            int choice;

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("❌ Invalid option\n");
                continue;
            }

            switch (choice)
            {
                case 1:
                    AddBooking();
                    break;

                case 2:
                    UpdateBooking();
                    break;

                case 3:
                    DeleteBooking();
                    break;

                case 4:
                    return;

                default:
                    Console.WriteLine("❌ Invalid option\n");
                    break;
            }
        }
    }
}