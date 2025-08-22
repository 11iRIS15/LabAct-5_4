using System;
using System.Collections.Generic;

class LibraryItem
{
    public string Type { get; private set; }
    public DateTime DueDate { get; private set; }
    public DateTime ReturnDate { get; private set; }

    private const int AmnestyDays = 2; // First 2 days are amnesty
    private const double BookFeePerDay = 0.50; // Fee for books
    private const double DvdFeePerDay = 1.00; // Fee for DVDs
    private const double MagFeePerDay = 0.75; // Fee for magazines
    private const double MaxFeeCap = 10.00; // Maximum fee cap

    public LibraryItem(string type, DateTime dueDate, DateTime returnDate)
    {
        Type = type.ToUpper();
        DueDate = dueDate;
        ReturnDate = returnDate;
    }

    public int LateDays()
    {
        if (ReturnDate <= DueDate.AddDays(AmnestyDays))
        {
            return 0; // No late fee within amnesty period
        }
        return (ReturnDate - DueDate).Days;
    }

    public double Fee()
    {
        int lateDays = LateDays();
        if (lateDays <= 0)
        {
            return 0.0; // No fee if within amnesty period or returned on time
        }

        double feePerDay = Type switch
        {
            "BOOK" => BookFeePerDay,
            "DVD" => DvdFeePerDay,
            "MAG" => MagFeePerDay,
            _ => 0.0
        };

        double totalFee = lateDays * feePerDay;
        return totalFee > MaxFeeCap ? MaxFeeCap : totalFee; // Cap the fee
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<LibraryItem> items = new List<LibraryItem>();
        Console.Write("Enter the number of borrowed items: ");
        int itemCount = int.Parse(Console.ReadLine());

        for (int i = 0; i < itemCount; i++)
        {
            Console.Write($"Enter type for item {i + 1} (book/DVD/mag): ");
            string type = Console.ReadLine();

            DateTime dueDate = GetDate($"Enter due date for item {i + 1} (yyyy-mm-dd): ");
            DateTime returnDate = GetDate($"Enter return date for item {i + 1} (yyyy-mm-dd): ");

            items.Add(new LibraryItem(type, dueDate, returnDate));
        }

        SummarizeFees(items);
    }

    static DateTime GetDate(string prompt)
    {
        DateTime date;
        while (true)
        {
            Console.Write(prompt);
            if (DateTime.TryParse(Console.ReadLine(), out date))
            {
                return date;
            }
            Console.WriteLine("Invalid date format. Please enter a date in the format yyyy-mm-dd.");
        }
    }

    static void SummarizeFees(List<LibraryItem> items)
    {
        double totalFees = 0.0;
        double highestFee = 0.0;
        LibraryItem highestOffender = null;

        foreach (var item in items)
        {
            double fee = item.Fee();
            totalFees += fee;

            if (fee > highestFee)
            {
                highestFee = fee;
                highestOffender = item;
            }

            Console.WriteLine($"Item Type: {item.Type}, Late Days: {item.LateDays()}, Fee: ${fee:F2}");
        }

        Console.WriteLine($"\nTotal Fees: ${totalFees:F2}");
        if (highestOffender != null)
        {
            Console.WriteLine($"Highest Offender: Type: {highestOffender.Type}, Fee: ${highestFee:F2}");
        }
    }
}
