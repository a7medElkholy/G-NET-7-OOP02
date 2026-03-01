using System;
using System.Runtime.Intrinsics.X86;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp3
{
    internal class Program
    {

        #region Question 1

        //public class BankAccount
        //{
        //    public string Owner;
        //    private double Balance;

        //    public BankAccount(string owner, double initialBalance)
        //    {
        //        Owner = owner;
        //        Balance = initialBalance;
        //    }

        //    public void Withdraw(double amount)
        //    {
        //        if (amount > 0 && amount <= Balance)
        //            Balance -= amount;
        //    }

        //    public double GetBalance()
        //    {
        //        return Balance;
        //    }
        //}

        #endregion


        #region Question 2

        ////feild
        //private double salary;


        ////property
        //public double Salary
        //{
        //    get { return salary; }
        //    set
        //    {
        //        if (value >= 0)
        //            salary = value;
        //    }
        //}

        ////example of read-only property
        //public class Employee
        //{
        //    public double BasicSalary { get; set; }
        //    public double Bonus { get; set; }

        //    public double TotalSalary   // Read-only property
        //    {
        //        get { return BasicSalary + Bonus; }
        //    }
        //}

        #endregion

        #region Part 2
        //public enum TicketType
        //{
        //    Standard,
        //    VIP,
        //    IMAX
        //}

        //public struct SeatLocation
        //{
        //    public char Row { get; set; }
        //    public int Number { get; set; }

        //    public SeatLocation(char row, int number)
        //    {
        //        Row = row;
        //        Number = number;
        //    }

        //    public override string ToString()
        //    {
        //        return $"{Row}{Number}";
        //    }
        //}

        //public class Ticket
        //{
        //    private static int ticketCounter = 0;

        //    private string movieName;
        //    private double price;

        //    public int TicketId { get; }

        //    public string MovieName
        //    {
        //        get => movieName;
        //        set
        //        {
        //            if (!string.IsNullOrWhiteSpace(value))
        //                movieName = value;
        //        }
        //    }

        //    public TicketType Type { get; set; }

        //    public SeatLocation Seat { get; set; }

        //    public double Price
        //    {
        //        get => price;
        //        set
        //        {
        //            if (value > 0)
        //                price = value;
        //        }
        //    }

        //    public double PriceAfterTax => Price * 1.14; 

        //    public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        //    {
        //        ticketCounter++;
        //        TicketId = ticketCounter;

        //        MovieName = movieName;
        //        Type = type;
        //        Seat = seat;
        //        Price = price;
        //    }

        //    public static int GetTotalTicketsSold()
        //    {
        //        return ticketCounter;
        //    }
        //}


        //public class Cinema
        //{
        //    private Ticket[] tickets = new Ticket[20];

        //    public Ticket this[int index]
        //    {
        //        get
        //        {
        //            if (index >= 0 && index < tickets.Length)
        //                return tickets[index];
        //            return null;
        //        }
        //        set
        //        {
        //            if (index >= 0 && index < tickets.Length)
        //                tickets[index] = value;
        //        }
        //    }

        //    public Ticket this[string movieName]
        //    {
        //        get
        //        {
        //            foreach (var t in tickets)
        //                if (t != null && t.MovieName.Equals(movieName, StringComparison.OrdinalIgnoreCase))
        //                    return t;
        //            return null;
        //        }
        //    }

        //    public bool AddTicket(Ticket t)
        //    {
        //        for (int i = 0; i < tickets.Length; i++)
        //        {
        //            if (tickets[i] == null)
        //            {
        //                tickets[i] = t;
        //                return true;
        //            }
        //        }
        //        return false;
        //    }
        //}

        //#endregion


        //public static class BookingHelper
        //{
        //    private static int bookingCounter = 0;

        //    public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        //    {
        //        double total = numberOfTickets * pricePerTicket;

        //        if (numberOfTickets >= 5)
        //            total *= 0.9; 

        //        return total;
        //    }

        //    public static string GenerateBookingReference()
        //    {
        //        bookingCounter++;
        //        return $"BK-{bookingCounter}";
        //    }
        //}

        static void Main(string[] args)
        {
            #region Question 1

            // use a validation method to ensure that the withdrawal amount is positive and does not exceed the current balance
            // use a private to make the balance field inaccessible from outside the class, and provide a public method to retrieve the current balance
            //because it breaks encapsulation, removes validation control, risks data integrity, and makes maintenance harder. OOP recommends keeping fields private and accessing them through methods or properties.
            #endregion


            #region Question 2

            //Field :
            //A variable inside a class Stores data directly Usually made private

            //Property :    
            //A member that provides controlled access to a field Can include logic for getting and setting values Can be public or private

            #endregion


            #region Question 3

            // Q1
            //It is called an Indexer.

            //purpose :
            //An indexer allows an object to be accessed like an array using [].

            // Q2
            //IndexOutOfRangeException

            // Q3
            //public string this[int index] {
            //   get {
            //      if (index >= 0 && index < names.Length)
            //        return names[index];
            //      else
            //        throw new IndexOutOfRangeException("Invalid index");
            //      }
            //   set {
            //      if (index >= 0 && index < names.Length)
            //        names[index] = value;
            //      else
            //        Console.WriteLine("Invalid index");
            //       }
            //}

            #endregion


            #region Question 4

            //static means the field belongs to the class itself, not to individual objects.
            //       | `TotalOrders`              | `Item`                       |
            //| -------------------------- | ---------------------------- |
            //| Static field | Instance field |
            //| Shared between all objects | Each object has its own copy |
            //| Accessed using class name  | Accessed using object        |



            // No.
            // Because:
            //Item is an instance field.
            //Static methods belong to the class, not to a specific object.
            //Static methods do not know which object’s Item to use.


            #endregion



            #region Part 2
            //Cinema cinema = new Cinema();

            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine($"\nEnter data for Ticket {i + 1}");

            //    Console.Write("Movie Name: ");
            //    string movie = Console.ReadLine();

            //    Console.Write("Ticket Type (Standard, VIP, IMAX): ");
            //    TicketType type = Enum.Parse<TicketType>(Console.ReadLine(), true);

            //    Console.Write("Seat Row: ");
            //    char row = Convert.ToChar(Console.ReadLine());

            //    Console.Write("Seat Number: ");
            //    int number = Convert.ToInt32(Console.ReadLine());

            //    Console.Write("Price: ");
            //    double price = Convert.ToDouble(Console.ReadLine());

            //    Ticket t = new Ticket(movie, type, new SeatLocation(row, number), price);
            //    cinema.AddTicket(t);
            //}

            //Console.WriteLine("\n--- All Tickets ---");
            //for (int i = 0; i < 3; i++)
            //{
            //    var t = cinema[i];
            //    if (t != null)
            //    {
            //        Console.WriteLine($"ID: {t.TicketId}, Movie: {t.MovieName}, Type: {t.Type}, Seat: {t.Seat}, Price: {t.Price}, After Tax: {t.PriceAfterTax}");
            //    }
            //}

            //Console.Write("\nSearch Movie Name: ");
            //string search = Console.ReadLine();

            //var found = cinema[search];
            //if (found != null)
            //    Console.WriteLine($"Found Ticket ID: {found.TicketId}");
            //else
            //    Console.WriteLine("Movie not found.");

            //Console.WriteLine($"\nTotal Tickets Sold: {Ticket.GetTotalTicketsSold()}");

            //Console.WriteLine("\nBooking References:");
            //Console.WriteLine(BookingHelper.GenerateBookingReference());
            //Console.WriteLine(BookingHelper.GenerateBookingReference());

            //double groupTotal = BookingHelper.CalcGroupDiscount(5, 80);
            //Console.WriteLine($"\nGroup Discount Total (5 tickets × 80): {groupTotal} EGP");
            #endregion




            //demo

            #region Property 


            #region Read-Only Property 
            //account01.AccountNumber = 1000;//invalid
            //Console.WriteLine(account02.AccountNumber);

            #endregion

            #region Write-Only Property 

            //account02.AccountNumber = 5000;//set
            //Console.WriteLine(account02.AccountNumber); //invalid



            #endregion

            #region Property with Private Setter

            //BankAccount account02 = new BankAccount("mariam", 1000, 5000)
            //{
            //	Pin = 123
            //};

            //account02.Pin = 456;

            //if(account02.HasBalance)
            //	Console.WriteLine("has balance");



            #endregion

            #endregion


            #region Static Fields

            //Student std01 = new Student("Mariam");
            //Console.WriteLine($"After first std01 : Totalstd  = {Student.TotalStudent}");

            //Student std02 = new Student("ahmed");
            //Console.WriteLine($"After first std02 : Totalstd  = {Student.TotalStudent}");

            //Console.WriteLine(std01.Name);




            #endregion

            #region Static Methods 

            //Console.WriteLine($"At first {Counter.GetCount()}");

            //Counter.Increment();
            //Counter.Increment();
            //Counter.Increment();


            //Console.WriteLine($"After Increment {Counter.GetCount()}");


            #endregion

            #region Static Constructor 

            //Product P1 = new Product("iphone", 30000);
            //Console.WriteLine(P1);

            //Console.WriteLine(Product.TotalProducts);


            #endregion

            #region Combining Static and Instance Members


            //Console.WriteLine($"First total account = {BankAccount.TotalAccount}");
            //Console.WriteLine($"First total bablane = {BankAccount.TotalBalance}");

            //BankAccount account01 = new BankAccount("mariam", 123, 3000);

            //Console.WriteLine("after create account");

            //Console.WriteLine($"First total account = {BankAccount.TotalAccount}");
            //Console.WriteLine($"First total bablane = {BankAccount.TotalBalance}");
            //BankAccount.TotalBalance = 2000;



            #endregion


        }
    }
}

