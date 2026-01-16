using LibrarySystem;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to library system");
            Library library = new Library();
            while (true)
            {
                Console.WriteLine("========================================");
                Console.WriteLine("Are you a librarian or a regular user?");
                Console.WriteLine("L - Librarian | R - Regular User | Q - Quit");
                Console.WriteLine("========================================");

                char userType = Console.ReadLine().ToLower()[0];

                if (userType == 'q')
                {
                    Console.WriteLine("Thank you for using the library system.Goodbye!");
                    break;
                }
                else if (userType == 'l')
                {
                    LibrarianMode(library);
                }
                else if (userType == 'r')
                {
                    RegularUserMode(library);
                }
                else
                {
                    Console.WriteLine("Invalid input");
                }
            }
        }
        static void LibrarianMode(Library library)
        {
            Console.WriteLine("Welcome Librarian, Enter your name");
            string librarianName = Console.ReadLine();
            Librarian librarian = new Librarian(librarianName);
            Console.WriteLine($"Welcome, {librarian.Name}");
            bool librarianActive = true;
            while (librarianActive)
            {
                Console.WriteLine("\n--- Librarian Menu ---");
                Console.WriteLine("A - Add book");
                Console.WriteLine("R - Remove book");
                Console.WriteLine("D - Display books");
                Console.WriteLine("E - Exit to main menu");
                Console.WriteLine("----------------------");
                char librarianChoice = Console.ReadLine().ToLower()[0];
                
                switch (librarianChoice)
                {
                    case 'a':
                        Console.WriteLine("Enter book details");
                        string bookName = Console.ReadLine();
                        string bookAuthor = Console.ReadLine();
                        int bookYear = Convert.ToInt32(Console.ReadLine());
                        Book book = new Book()
                        {
                            Title = bookName,
                            Author = bookAuthor,
                            Year = bookYear,
                        };
                        librarian.AddBooks(book, library);
                        break;
                    case 'r':
                        Console.WriteLine("Enter book name to remove");
                        bookName = Console.ReadLine();
                        book = new Book()
                        {
                            Title = bookName,
                        };
                        librarian.RemoveBooks(book, library);
                        break;
                    case 'd':
                        Console.WriteLine("The book list: ");
                        librarian.DisplayBooks(library);
                        break;
                    case 'e':
                        librarianActive = false;
                        Console.WriteLine("Returning to main menu...");
                        break;
                    default:
                        Environment.Exit(0);
                        break;
                }
            }
        }
        static void RegularUserMode(Library library)
        {
            Console.WriteLine("Welcome, Enter your name");
            string UserName = Console.ReadLine();
            LibraryUser libraryUser = new LibraryUser(UserName);
            Console.WriteLine($"Welcome, {libraryUser.Name}");

            bool userActive = true;
            while (userActive)
            {
                Console.WriteLine("\n--- User Menu ---");
                Console.WriteLine("B - Borrow book");
                Console.WriteLine("D - Display books");
                Console.WriteLine("E - Exit to main menu");
                Console.WriteLine("-----------------");
                char UserChoice = Console.ReadLine().ToLower()[0];

                switch (UserChoice)
                {
                    case 'd':
                        Console.WriteLine("The book list: ");
                        libraryUser.DisplayBooks(library);
                        break;
                    case 'b':
                        Console.WriteLine("Enter book details to borrow");
                        string bookName = Console.ReadLine();
                        string bookAuthor = Console.ReadLine();
                        int bookYear = Convert.ToInt32(Console.ReadLine());
                        Book book = new Book()
                        {
                            Title = bookName,
                            Author = bookAuthor,
                            Year = bookYear,
                        };
                        libraryUser.BorrowBooks(book, library);
                        break;
                    case 'e':
                        userActive = false;
                        Console.WriteLine("Returning to main menu...");
                        break;
                    default:
                        Environment.Exit(0);
                        break;
                }
            }
        }
    }
}
