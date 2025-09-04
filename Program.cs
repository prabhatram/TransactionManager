using System;
using System.Collections.Generic;

public enum Category
{
    Food = 1,
    Transport,
    Entertainment,
    Other
}

public class Transaction
{
    public int Id { get; }
    public DateTime Date { get; }
    public decimal Amount { get; }
    public string Description { get; }
    public Category Category { get; }

    public Transaction(int id, DateTime date, string description, decimal amount, Category category)
    {
        Id = id;
        Date = date;
        Description = description;
        Amount = amount;
        Category = category;
    }

    public override string ToString()
    {
        return $"{Id}) {Date:dd-MM-yyyy} - {Description} - {Amount:C} - {Category}";
    }
}

public class Program
{
    private static List<Transaction> transactions = new();

    public static void Main()
    {
        Console.WriteLine("Welcome! Add a transaction.");

        Console.Write("Enter description: ");
        string description = Console.ReadLine() ?? "No description";

        Console.Write("Enter amount: ");
        string amountStr = Console.ReadLine();
        decimal amount = decimal.Parse(amountStr);

        Console.WriteLine("Available Categories: ");
        foreach (var cat in Enum.GetValues<Category>())
            Console.WriteLine($" {(int)cat} - {cat}");

        Console.Write("Choose category by typing its name: ");
        string categoryStr = Console.ReadLine();

        Category selectedCategory;
        Enum.TryParse(categoryStr, out selectedCategory);

        var transaction = new Transaction(1, DateTime.Now, description, amount, selectedCategory);
        transactions.Add(transaction);

        Console.WriteLine("\nSaved Transactions:");
        for (int i = 0; i < transactions.Count; i++)
        {
            Console.WriteLine(transactions[i]);
        }

        if (selectedCategory == Category.Food)
            Console.WriteLine("Eat healthy!");
        else if (categoryStr == "Transport")
            Console.WriteLine("Remember to buy your monthly pass!");
    }
}

