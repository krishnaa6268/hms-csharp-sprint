using System;

//   Handles checkout, billing, and payment
public class BillingService
{
    private PaymentService paymentService = new PaymentService();

    //   Shared reservation service
    private ReservationService reservationService;

    //   Constructor
    public BillingService(ReservationService reservationService)
    {
        this.reservationService = reservationService;
    }

    //   CUSTOMER CHECKOUT
    public void Checkout()
    {
        Billing bill = new Billing();

        Console.Write("Enter Reservation ID: ");
        int id;

        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("❌ Invalid Reservation ID\n");
            return;
        }

        //   Get same reservation
        var reservation = reservationService.GetReservationById(id);

        if (reservation == null)
        {
            Console.WriteLine("❌ Reservation not found\n");
            return;
        }

        //   Use SAME values
        bill.ReservationId = reservation.ReservationId;
        bill.RoomCharge = reservation.RoomCharge;
        bill.ServiceCharge = reservation.ServiceCharge;
        bill.TotalAmount = reservation.TotalAmount;

        //   Show bill
        Console.WriteLine("\n====== BILL DETAILS ======");
        Console.WriteLine($"Reservation ID : {bill.ReservationId}");
        Console.WriteLine($"Room Charges   : ₹{bill.RoomCharge}");
        Console.WriteLine($"Extra Charges  : ₹{bill.ServiceCharge}");
        Console.WriteLine($"Total Amount   : ₹{bill.TotalAmount}");
        Console.WriteLine("==========================");

        Console.WriteLine("\n1. Pay Bill");
        Console.WriteLine("2. Cancel");

        int choice;

        if (!int.TryParse(Console.ReadLine(), out choice))
        {
            Console.WriteLine("❌ Invalid input\n");
            return;
        }

        if (choice == 1)
        {
            PayBill(bill);
        }
        else
        {
            Console.WriteLine("❌ Payment Cancelled\n");
        }
    }

    //   PAYMENT LOGIC (IMPORTANT FIX)
    private void PayBill(Billing bill)
    {
        Console.WriteLine("\n🔄 Redirecting to Payment Page...\n");

        bool isPaid = paymentService.MakePayment(bill.TotalAmount);


        if (isPaid)
        {
            GenerateInvoice(bill); //   success only
        }
        else
        {
            Console.WriteLine("❌ Payment Failed. Returning to menu...\n");
            return; //   back to menu
        }
    }

    //   CUSTOMER INVOICE
    private void GenerateInvoice(Billing bill)
    {
        Console.WriteLine("\n====== FINAL INVOICE ======");
        Console.WriteLine($"Reservation ID : {bill.ReservationId}");
        Console.WriteLine($"Room Charges   : ₹{bill.RoomCharge}");
        Console.WriteLine($"Extra Charges  : ₹{bill.ServiceCharge}");
        Console.WriteLine($"Total Paid     : ₹{bill.TotalAmount}");
        Console.WriteLine("Payment Status : PAID  ");
        Console.WriteLine("===========================\n");
    }

    //   ADMIN INVOICE
    public void GenerateInvoiceForUser()
    {
        Console.Write("Enter Reservation ID: ");
        int id;

        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("❌ Invalid Reservation ID\n");
            return;
        }

        var reservation = reservationService.GetReservationById(id);

        if (reservation == null)
        {
            Console.WriteLine("❌ Reservation not found\n");
            return;
        }

        Console.WriteLine("\n====== INVOICE DETAILS ======");
        Console.WriteLine($"User ID        : {reservation.UserID}");
        Console.WriteLine($"Reservation ID : {reservation.ReservationId}");
        Console.WriteLine($"Room Charges   : ₹{reservation.RoomCharge}");
        Console.WriteLine($"Extra Charges  : ₹{reservation.ServiceCharge}");
        Console.WriteLine($"Total Amount   : ₹{reservation.TotalAmount}");
        Console.WriteLine("============================\n");

        Console.WriteLine("  Invoice Generated Successfully!\n");
    }
}