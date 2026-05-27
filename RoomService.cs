using System;
using System.Collections.Generic;
using System.Linq;

// Handles room operations
//kartik
public class RoomService
{
    private List<Room> rooms = new List<Room>();

    //   Constructor (add default rooms)
    public RoomService()
    {
        rooms.Add(new Room { RoomId = 1, Type = "1BHK", AvailabilityDate = "2026-05-25", Status = "Vacant", Price = 2000, Place = "Hyderabad" });
        rooms.Add(new Room { RoomId = 2, Type = "2BHK", AvailabilityDate = "2026-05-28", Status = "Occupied", Price = 3500, Place = "Hyderabad" });
        rooms.Add(new Room { RoomId = 3, Type = "3BHK", AvailabilityDate = "2026-06-01", Status = "Vacant", Price = 5000, Place = "Hyderabad" });
    }

    //   Customer View Rooms
    public void ViewRooms()
    {
        Console.WriteLine("\n--- Room Availability ---");

        foreach (var r in rooms)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Room ID     : {r.RoomId}");
            Console.WriteLine($"Type        : {r.Type}");
            Console.WriteLine($"Status      : {r.Status}");
            Console.WriteLine($"Available   : {r.AvailabilityDate}");
            Console.WriteLine($"Price       : ₹{r.Price}");
            Console.WriteLine($"Place       : {r.Place}");
        }

        Console.WriteLine("--------------------------------\n");
    }

    //   Admin Update Room Status
  public void UpdateRoom()
{
    int id;

    while (true)
    {
        Console.Write("Enter Room ID (or 'q' to cancel): ");
        string input = Console.ReadLine();

        if (input != null && input.ToLower() == "q")
        {
            Console.WriteLine("Operation cancelled.\n");
            return;
        }

        if (int.TryParse(input, out id))
            break;

        Console.WriteLine("Invalid input. Please enter a valid number.");
    }

    var room = rooms.FirstOrDefault(r => r.RoomId == id);

    if (room != null)
    {
        while (true)
        {
            Console.Write("Enter Status (Vacant/Occupied) or 'q' to cancel: ");
            string status = Console.ReadLine();

            if (status != null && status.ToLower() == "q")
            {
                Console.WriteLine("Operation cancelled.\n");
                return;
            }

            if (status != null &&
                (status.Equals("Vacant", StringComparison.OrdinalIgnoreCase) ||
                 status.Equals("Occupied", StringComparison.OrdinalIgnoreCase)))
            {
                room.Status = status;
                break;
            }

            Console.WriteLine("Invalid status. Enter 'Vacant' or 'Occupied'.");
        }

        while (true)
        {
            Console.Write("Enter New Availability Date (yyyy-MM-dd) or 'q' to cancel: ");
            string dateInput = Console.ReadLine();

            if (dateInput != null && dateInput.ToLower() == "q")
            {
                Console.WriteLine("Operation cancelled.\n");
                return;
            }

            if (DateTime.TryParse(dateInput, out DateTime date))
            {
                room.AvailabilityDate = date.ToString("yyyy-MM-dd");
                break;
            }

            Console.WriteLine("Invalid date format. Try again.");
        }

        Console.WriteLine("Room updated successfully\n");
    }
    else
    {
        Console.WriteLine("Room not found\n");
    }
}

  }

