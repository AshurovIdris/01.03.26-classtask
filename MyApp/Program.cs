// public class Book
// {
//     public string Title;
//     public string Author;
//     public int Year;
//     public string Genre;

//     public Book(string title, string author, int year, string genre)
//     {
//         Title = title;
//         Author = author;
//         Year = year;
//         Genre = genre;
//     }

//     public void PrintInfo()
//     {
//         Console.WriteLine("Title: " + Title +
//                           ", Author: " + Author +
//                           ", Year: " + Year +
//                           ", Genre: " + Genre);
//     }
// }

// public class Library
// {
//     private List<Book> books = new List<Book>();

//     public void AddBook(Book book)
//     {
//         books.Add(book);
//     }

//     public void RemoveBook(string title)
//     {
//         for (int i = 0; i < books.Count; i++)
//         {
//             if (books[i].Title == title)
//             {
//                 books.RemoveAt(i);
//                 Console.WriteLine("Book removed.");
//                 return;
//             }
//         }

//         Console.WriteLine("Book not found.");
//     }

//     public List<Book> SearchBookByAuthor(string author)
//     {
//         List<Book> result = new List<Book>();

//         foreach (Book book in books)
//         {
//             if (book.Author == author)
//             {
//                 result.Add(book);
//             }
//         }

//         return result;
//     }

//     public List<Book> SearchBookByYear(int year)
//     {
//         List<Book> result = new List<Book>();

//         foreach (Book book in books)
//         {
//             if (book.Year > year)
//             {
//                 result.Add(book);
//             }
//         }

//         return result;
//     }

//     public List<Book> SearchBookByGenre(string genre)
//     {
//         List<Book> result = new List<Book>();

//         foreach (Book book in books)
//         {
//             if (book.Genre == genre)
//             {
//                 result.Add(book);
//             }
//         }

//         return result;
//     }

//     public int GetBookCount()
//     {
//         return books.Count;
//     }

//     public void PrintBooks(List<Book> list)
//     {
//         foreach (Book book in list)
//         {
//             book.PrintInfo();
//         }
//     }
// }

// public class Program
// {
//     public void Run()
//     {
//         Library library = new Library();

//         library.AddBook(new Book("C# Basics", "John", 2020, "Programming"));
//         library.AddBook(new Book("OOP Guide", "Anna", 2018, "Education"));
//         library.AddBook(new Book("Advanced C#", "John", 2022, "Programming"));

//         Console.WriteLine("Total books: " + library.GetBookCount());

//         Console.WriteLine("\nBooks by John:");
//         library.PrintBooks(library.SearchBookByAuthor("John"));

//         Console.WriteLine("\nBooks after 2019:");
//         library.PrintBooks(library.SearchBookByYear(2019));

//         Console.WriteLine("\nProgramming books:");
//         library.PrintBooks(library.SearchBookByGenre("Programming"));

//         library.RemoveBook("OOP Guide");

//         Console.WriteLine("\nTotal books after remove: " + library.GetBookCount());
//     }








// ---------------------------------------------------------------------------------------------------
// ---------------------------------------------------------------------------------------------------
// ---------------------------------------------------------------------------------------------------







// Task3

// public class Book
// {
//     public string Title;
//     public string Author;
//     public int Pages;
//     public int Year;

//     public Book(string title, string author, int pages, int year)
//     {
//         Title = title;
//         Author = author;
//         Pages = pages;
//         Year = year;
//     }

//     public void PrintEverything()
//     {
//         Console.WriteLine($"Title: {Title}, Author: {Author}, Pages: {Pages}, Year: {Year}");
//     }

//     public void PrintTitle()
//     {
//         Console.WriteLine(Title);
//     }

//     public void PrintAuthor()
//     {
//         Console.WriteLine(Author);
//     }
// }

// public class program
// {
//     public static void Main()
//     {
//         List<Book> books = new List<Book>();

//         while (true)
//         {
//             Console.Write("Enter book title (empty to stop): ");
//             string title = Console.ReadLine();
//             if (string.IsNullOrEmpty(title))
//                 break;

//             Console.Write("Enter author name: ");
//             string author = Console.ReadLine();

//             Console.Write("Enter number of pages: ");
//             int pages;
//             int.TryParse(Console.ReadLine(), out pages);

//             Console.Write("Enter publication year: ");
//             int year;
//             int.TryParse(Console.ReadLine(), out year);

//             books.Add(new Book(title, author, pages, year));
//             Console.WriteLine();
//         }

//         Console.WriteLine("What to print? (Everything / Title / Author)");
//         string choice = Console.ReadLine();

//         if (choice == "Everything")
//         {
//             foreach (var book in books)
//                 book.PrintEverything();
//         }
//         else if (choice == "Title")
//         {
//             foreach (var book in books)
//                 book.PrintTitle();
//         }
//         else if (choice == "Author")
//         {
//             foreach (var book in books)
//                 book.PrintAuthor();
//         }   }
// }




// ---------------------------------------------------------------------------------------------------
// ---------------------------------------------------------------------------------------------------
// ---------------------------------------------------------------------------------------------------




// public class Debt
// {
//     private double balance;
//     private double interestRate;

//     public Debt(double initialBalance, double initialInterestRate)
//     {
//         balance = initialBalance;
//         interestRate = initialInterestRate;
//     }

//     public void PrintBalance()
//     {
//         Console.WriteLine(balance);
//     }

//     public void WaitOneYear()
//     {
//         balance = balance + (balance * interestRate);
//     }
// }

// public class Program
// {
//     public static void Main()
//     {
//         Debt mortgage = new Debt(100000, 0.01);

//         mortgage.PrintBalance();
//         mortgage.WaitOneYear();
//         mortgage.PrintBalance();
//         mortgage.WaitOneYear();
//         mortgage.PrintBalance();
//     }
// }



