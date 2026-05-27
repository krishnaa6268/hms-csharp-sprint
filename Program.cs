using System;

class Program
{
    static void Main(string[] args)
    {
        UserService userService = new UserService();

        //   FIX: Create ONE shared ReservationService
        ReservationService reservationService = new ReservationService();

        //   FIX: Pass it into LoginService
        LoginService loginService = new LoginService(reservationService);

        while (true)
        {
            Console.WriteLine("\n====== MAIN MENU ======");
            Console.WriteLine("1. User Management");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");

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
                    UserManagementMenu(userService);
                    break;

                case 2:
                    loginService.Login(userService.GetUsers());
                    break;

                case 3:
                    Console.WriteLine("Exiting...");
                    return;

                default:
                    Console.WriteLine("Invalid option\n");
                    break;
            }
        }
    }

    static void UserManagementMenu(UserService userService)
    {
        while (true)
        {
            Console.WriteLine("\n--- User Management ---");
            Console.WriteLine("1. Register User");
            Console.WriteLine("2. Update User");
            Console.WriteLine("3. Delete User");
            Console.WriteLine("4. View Users");
            Console.WriteLine("5. Back");

            Console.Write("Choose option: ");
            int option;

            if (!int.TryParse(Console.ReadLine(), out option))
            {
                Console.WriteLine("Invalid input\n");
                continue;
            }

            switch (option)
            {
                case 1:
                    userService.RegisterUser();
                    break;

                case 2:
                    userService.UpdateUser();
                    break;

                case 3:
                    userService.DeleteUser();
                    break;

                case 4:
                    userService.ViewUsers();
                    break;

                case 5:
                    return;

                default:
                    Console.WriteLine("Invalid option\n");
                    break;
            }
        }
    }
}