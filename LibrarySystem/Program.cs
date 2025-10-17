using System;
using LibrarySystem.Models;
using LibrarySystem.Services;

class Program
{
    static void Main()
    {
        var library = new Library();

        var b1 = new Book(1, "1984", "George Orwell");
        var e1 = new EBook(2, "C# Fundamentals", 5.2);
        var a1 = new AudioBook(3, "Sherlock Holmes", 7.5);

        library.AddItem(b1);
        library.AddItem(e1);
        library.AddItem(a1);

        library.ShowAllItems();

        Console.WriteLine($"\nTotal Items: {Validator.TotalItems}");

        // Borrow items -> triggers events
        b1.BorrowItem();     // triggers OnItemUnavailable event
        e1.BorrowItem();

        // Try borrowing again to see availability check
        b1.BorrowItem();

        // Return and borrow again
        b1.ReturnItem();
        b1.BorrowItem();

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
