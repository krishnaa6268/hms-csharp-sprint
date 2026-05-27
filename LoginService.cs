using System;
using System.Collections.Generic;
using System.Linq;

//   Handles login + menus
public class LoginService
{
    //   Shared services (FIXED)
    private ReservationService reservationService;
    private BillingService billingService;

    private ComplaintService complaintService = new ComplaintService();
    private SupportService supportService = new SupportService();
    private RoomService roomService = new RoomService();
    private BookingService bookingService = new BookingService();

    //   CONSTRUCTOR (VERY IMPORTANT  )
    public LoginService(ReservationService reservationService)
    {
        this.reservationService = reservationService;

        //   Pass same object to BillingService
        this.billingService = new BillingService(reservationService);
    }

    //   LOGIN
    public void Login(List<UserProfile> users)
    {
        Console.Write("Enter UserID: ");
        string id = Console.ReadLine();

        Console.Write("Enter Password: ");
        string password = Console.ReadLine();

        var user = users.FirstOrDefault(u => u.UserID == id && u.Password == password);

        if (user != null)
        {
            Console.WriteLine($"\n  Welcome {user.FullName} ({user.Role})");

            if (user.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                ShowAdminMenu();
            }
            else
            {
                ShowCustomerMenu();
            }
        }
        else
        {
            Console.WriteLine("❌ Invalid credentials\n");
        }
    }

    //     CUSTOMER MENU
    private void ShowCustomerMenu()
    {
        while (true)
        {
            Console.WriteLine("\n====== CUSTOMER MENU ======");
            Console.WriteLine("1. Reservation");
            Console.WriteLine("2. Booking History");
            Console.WriteLine("3. Room Status");
            Console.WriteLine("4. Checkout Billing");
            Console.WriteLine("5. Complaint");
            Console.WriteLine("6. Contact Support");
            Console.WriteLine("7. Logout");

            Console.Write("Choose option: ");
            int choice;

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input\n");
                continue;
            }

            switch (choice)
            {
                case 1:
                    ReservationMenu();
                    break;

                case 2:
                    reservationService.ViewBookingHistory();
                    break;

                case 3:
                    roomService.ViewRooms();
                    break;

                case 4:
                    billingService.Checkout(); //   FIXED
                    break;

                case 5:
                    complaintService.AddComplaint();
                    break;

                case 6:
                    supportService.ShowContact();
                    break;

                case 7:
                    Console.WriteLine("Logging out...\n");
                    return;

                default:
                    Console.WriteLine("❌ Invalid option\n");
                    break;
            }
        }
    }

    //   RESERVATION MENU
    private void ReservationMenu()
    {
        while (true)
        {
            Console.WriteLine("\n--- Reservation Menu ---");
            Console.WriteLine("1. Add Reservation");
            Console.WriteLine("2. Update Reservation");
            Console.WriteLine("3. Delete Reservation");
            Console.WriteLine("4. Back");

            int option = Convert.ToInt32(Console.ReadLine());

            switch (option)
            {
                case 1:
                    reservationService.AddReservation();
                    break;

                case 2:
                    reservationService.UpdateReservation();
                    break;

                case 3:
                    reservationService.DeleteReservation();
                    break;

                case 4:
                    return;

                default:
                    Console.WriteLine("❌ Invalid option\n");
                    break;
            }
        }
    }

    //     ADMIN MENU
    private void ShowAdminMenu()
    {
        while (true)
        {
            Console.WriteLine("\n====== ADMIN MENU ======");
            Console.WriteLine("1. Booking Services");
            Console.WriteLine("2. Booking History");
            Console.WriteLine("3. Booking History by ID");
            Console.WriteLine("4. Update Room Status");
            Console.WriteLine("5. Billing Invoice");
            Console.WriteLine("6. View Complaint");
            Console.WriteLine("7. Logout");

            Console.Write("Choose option: ");
            int choice;

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input\n");
                continue;
            }

            switch (choice)
            {
                case 1:
                    bookingService.BookingMenu();
                    break;

                case 2:
                    reservationService.ViewBookingHistory();
                    break;

                case 3:
                    reservationService.ViewBookingHistoryByUserId();
                    break;

                case 4:
                    roomService.UpdateRoom();
                    break;

                case 5:
                    billingService.GenerateInvoiceForUser(); //   FIXED
                    break;

                case 6:
                    complaintService.ViewComplaints();
                    break;

                case 7:
                    Console.WriteLine("Logging out...\n");
                    return;

                default:
                    Console.WriteLine("❌ Invalid option\n");
                    break;
            }
        }
    }
}