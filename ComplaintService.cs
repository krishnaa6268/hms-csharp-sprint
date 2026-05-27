using System;
using System.Collections.Generic;

//   Handles complaint operations (Customer + Admin)
public class ComplaintService
{
    //   List to store complaints (acts like ArrayList)
    private List<Complaint> complaints = new List<Complaint>();

    //     CUSTOMER: Add Complaint (US006)
    public void AddComplaint()
    {
        Complaint c = new Complaint();

        Console.Write("Enter User Name: ");
        c.UserName = Console.ReadLine();

        Console.Write("Enter Contact Number: ");
        c.ContactNumber = Convert.ToInt64(Console.ReadLine());

        Console.Write("Enter Room Number: ");
        c.RoomNumber = Convert.ToInt32(Console.ReadLine());

        //   Complaint types menu
        Console.WriteLine("\nSelect Complaint Type:");
        Console.WriteLine("1. Poor housekeeping");
        Console.WriteLine("2. Noisy guests");
        Console.WriteLine("3. Uncomfortable beds");
        Console.WriteLine("4. Slow service");
        Console.WriteLine("5. Lack of amenities");
        Console.WriteLine("6. Unfriendly staff");

        int option = Convert.ToInt32(Console.ReadLine());

        string[] types =
        {
            "Poor housekeeping",
            "Noisy guests",
            "Uncomfortable beds",
            "Slow service",
            "Lack of amenities",
            "Unfriendly staff"
        };

        //   Assign selected complaint type
        if (option >= 1 && option <= 6)
        {
            c.ComplaintType = types[option - 1];
        }
        else
        {
            Console.WriteLine("Invalid option, defaulting to 'General'");
            c.ComplaintType = "General";
        }

        Console.Write("Enter Rating (1 to 5): ");
        c.Rating = Convert.ToInt32(Console.ReadLine());

        //   Add to list
        complaints.Add(c);

        Console.WriteLine("\n  Successfully registered Complaint\n");
    }

    //     ADMIN: View all complaints (US012)
    public void ViewComplaints()
    {
        Console.WriteLine("\n====== COMPLAINT LIST ======");

        //   Check if no complaints exist
        if (complaints.Count == 0)
        {
            Console.WriteLine("No complaints available.\n");
            return;
        }

        //   Display all complaints
        foreach (var c in complaints)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"User Name      : {c.UserName}");
            Console.WriteLine($"Contact Number : {c.ContactNumber}");
            Console.WriteLine($"Room Number    : {c.RoomNumber}");
            Console.WriteLine($"Complaint Type : {c.ComplaintType}");
            Console.WriteLine($"Rating         : {c.Rating}/5");
        }

        Console.WriteLine("--------------------------------\n");
    }
}