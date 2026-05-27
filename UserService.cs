using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

public class UserService
{
    private List<UserProfile> users = new List<UserProfile>();
    private string filePath = "users.txt";

    //   Constructor
    public UserService()
    {
        LoadUsers();
    }

    //   Load users from file
    private void LoadUsers()
    {
        if (!File.Exists(filePath))
            return;

        var lines = File.ReadAllLines(filePath);

        foreach (var line in lines)
        {
            var parts = line.Split(',');

            if (parts.Length == 6)
            {
                users.Add(new UserProfile
                {
                    UserID = parts[0],
                    FullName = parts[1],
                    Email = parts[2],
                    MobileNumber = parts[3],
                    Password = parts[4],
                    Role = parts[5]
                });
            }
        }
    }

    //   Save users to file
    private void SaveUsers()
    {
        var lines = users.Select(u =>
            $"{u.UserID},{u.FullName},{u.Email},{u.MobileNumber},{u.Password},{u.Role}");

        File.WriteAllLines(filePath, lines);
    }

    //   Register User
    public void RegisterUser()
    {
        UserProfile user = new UserProfile();

        //   USER ID (no duplicate)
        while (true)
        {
            Console.Write("Enter UserID: ");
            user.UserID = Console.ReadLine();

            bool isDuplicate = users.Any(u => u.UserID == user.UserID);

            if (!string.IsNullOrEmpty(user.UserID) &&
                user.UserID.All(char.IsDigit) &&
                user.UserID.Length >= 5 &&
                !isDuplicate)
                break;

            if (isDuplicate)
                Console.WriteLine("❌ UserID already exists.\n");
            else
                Console.WriteLine("❌ Invalid UserID.\n");
        }

        //   NAME
        while (true)
        {
            Console.Write("Enter Full Name: ");
            user.FullName = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(user.FullName) &&
                user.FullName.Length >= 3)
                break;

            Console.WriteLine("❌ Name must be at least 3 characters.\n");
        }

        //   EMAIL
        while (true)
        {
            Console.Write("Enter Email: ");
            user.Email = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(user.Email) &&
                user.Email.EndsWith("@gmail.com"))
                break;

            Console.WriteLine("❌ Email must end with @gmail.com\n");
        }

        //   MOBILE
        while (true)
        {
            Console.Write("Enter Mobile Number: ");
            user.MobileNumber = Console.ReadLine();

            if (!string.IsNullOrEmpty(user.MobileNumber) &&
                user.MobileNumber.Length == 10 &&
                (user.MobileNumber.StartsWith("7") ||
                 user.MobileNumber.StartsWith("8") ||
                 user.MobileNumber.StartsWith("9")) &&
                user.MobileNumber.All(char.IsDigit))
                break;

            Console.WriteLine("❌ Invalid mobile number\n");
        }

        //   PASSWORD
        while (true)
        {
            Console.Write("Enter Password: ");
            user.Password = Console.ReadLine();

            if (!string.IsNullOrEmpty(user.Password) &&
                user.Password.Any(char.IsUpper) &&
                user.Password.Any(char.IsLower) &&
                user.Password.Any(char.IsDigit) &&
                user.Password.Any(ch => !char.IsLetterOrDigit(ch)))
                break;

            Console.WriteLine("❌ Weak password\n");
        }

        //   ROLE
        while (true)
        {
            Console.Write("Enter Role (Admin/Customer): ");
            user.Role = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(user.Role) &&
                (user.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                 user.Role.Equals("Customer", StringComparison.OrdinalIgnoreCase)))
                break;

            Console.WriteLine("❌ Role must be Admin or Customer\n");
        }

        users.Add(user);
        SaveUsers(); //   save permanently

        Console.WriteLine("\n  Registration successful\n");
    }

    //   Update User
    public void UpdateUser()
    {
        Console.Write("Enter User ID: ");
        string id = Console.ReadLine();

        var user = users.FirstOrDefault(u => u.UserID == id);

        if (user == null)
        {
            Console.WriteLine("❌ User not found\n");
            return;
        }

        Console.Write("Enter New Email: ");
        user.Email = Console.ReadLine();

        SaveUsers(); //   save changes

        Console.WriteLine("  Updated successfully\n");
    }

    //   Delete User
    public void DeleteUser()
    {
        Console.Write("Enter User ID: ");
        string id = Console.ReadLine();

        var user = users.FirstOrDefault(u => u.UserID == id);

        if (user == null)
        {
            Console.WriteLine("❌ User not found\n");
            return;
        }

        users.Remove(user);
        SaveUsers(); //   save changes

        Console.WriteLine("  User deleted\n");
    }

    //   Get Users (FIXES YOUR ERROR)
    public List<UserProfile> GetUsers()
    {
        return users;
    }

    //   View Users
    public void ViewUsers()
    {
        if (users.Count == 0)
        {
            Console.WriteLine("No users found\n");
            return;
        }

        foreach (var u in users)
        {
            Console.WriteLine("----------------------");
            Console.WriteLine($"ID   : {u.UserID}");
            Console.WriteLine($"Name : {u.FullName}");
            Console.WriteLine($"Email: {u.Email}");
            Console.WriteLine($"Role : {u.Role}");
        }
    }

    //   View customer details
    public void ViewCustomerDetails()
    {
        var customers = users.Where(u =>
            u.Role.Equals("Customer", StringComparison.OrdinalIgnoreCase));

        foreach (var c in customers)
        {
            Console.WriteLine("----------------------");
            Console.WriteLine($"ID   : {c.UserID}");
            Console.WriteLine($"Name : {c.FullName}");
            Console.WriteLine($"Phone: {c.MobileNumber}");
            Console.WriteLine($"Email: {c.Email}");
        }
    }
}