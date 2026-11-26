
public class Book
{
    public string Title { get; set; } = "";
    public bool IsCheckedOut { get; set; } = false;
}

public class Program
{
    static List<Book> books = new()
    {
        new Book { Title = "Clean Code" },
        new Book { Title = "C# Fundamentals" },
        new Book { Title = "Design Patterns" },
        new Book { Title = "The Pragmatic Programmer" },
        new Book { Title = "Atomic Habits" }
    };

    static int borrowedCount = 0;
    const int MaxBorrowLimit = 3;

    public static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== LIBRARY MANAGEMENT SYSTEM ===");
            Console.WriteLine("1. View Books");
            Console.WriteLine("2. Search Book");
            Console.WriteLine("3. Borrow Book");
            Console.WriteLine("4. Return Book");
            Console.WriteLine("5. Exit");
            Console.Write("Choose: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    ViewBooks();
                    break;

                case "2":
                    SearchBook();
                    break;

                case "3":
                    BorrowBook();
                    break;

                case "4":
                    ReturnBook();
                    break;

                case "5":
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    // Helper method to find a book
    static Book? FindBook(string title)
    {
        foreach (Book book in books)
        {
            if (string.Equals(
                book.Title,
                title,
                StringComparison.OrdinalIgnoreCase))
            {
                return book;
            }
        }

        return null;
    }

    // Display all books
    static void ViewBooks()
    {
        foreach (Book book in books)
        {
            string status = book.IsCheckedOut
                ? "Checked Out"
                : "Available";

            Console.WriteLine($"{book.Title} - {status}");
        }

        Console.WriteLine(
            $"Borrowed Books: {borrowedCount}/{MaxBorrowLimit}");
    }

    // Feature 1: Search for a book
    static void SearchBook()
    {
        Console.Write("Enter book title to search: ");
        string title = (Console.ReadLine() ?? "").Trim();

        Book? book = FindBook(title);

        if (book == null)
        {
            Console.WriteLine("Book is not in the collection.");
        }
        else if (book.IsCheckedOut)
        {
            Console.WriteLine(
                "Book found, but it is currently checked out.");
        }
        else
        {
            Console.WriteLine(
                "Book found! It is available.");
        }
    }

    // Feature 2: Borrowing limit
    // Feature 3: Mark book as checked out
    static void BorrowBook()
    {
        if (borrowedCount >= MaxBorrowLimit)
        {
            Console.WriteLine(
                "Borrowing limit reached! Maximum 3 books.");
            return;
        }

        Console.Write("Enter book title to borrow: ");
        string title = (Console.ReadLine() ?? "").Trim();

        Book? book = FindBook(title);

        if (book == null)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        if (book.IsCheckedOut)
        {
            Console.WriteLine("Book is already checked out.");
            return;
        }

        book.IsCheckedOut = true;
        borrowedCount++;

        Console.WriteLine("Book borrowed successfully!");
        Console.WriteLine(
            $"Borrowed Books: {borrowedCount}/{MaxBorrowLimit}");
    }

    // Feature 3: Remove checked-out flag
    static void ReturnBook()
    {
        Console.Write("Enter book title to return: ");
        string title = (Console.ReadLine() ?? "").Trim();

        Book? book = FindBook(title);

        if (book == null)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        if (!book.IsCheckedOut)
        {
            Console.WriteLine("This book is not checked out.");
            return;
        }

        book.IsCheckedOut = false;
        borrowedCount--;

        Console.WriteLine("Book returned successfully!");
        Console.WriteLine(
            $"Borrowed Books: {borrowedCount}/{MaxBorrowLimit}");
    }
}
