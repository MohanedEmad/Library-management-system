using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class Library
    {
        private Book[] books = new Book[100];
        int booksCounter = 0;
        private Book[] borrowedBooks = new Book[50];
        int borrowedBooksCounter = 0;

        public void Add(Book book)
        {
            if (booksCounter < books.Length)
            {
                books[booksCounter] = book;
                booksCounter++;
                Console.WriteLine("Book added successfuly");
            }
            else
            {
                Console.WriteLine("Library is full, Cant add new books");
            }
        }

        public void Remove(Book book)
        {
            int index = -1;
            for (int i = 0; i < books.Length; i++)
            {
                if (books[i] != null && books[i].Title == book.Title)
                {
                    index = i; 
                    break;
                }
            }
            if (index == -1)
            {
                Console.WriteLine("Book not found");
                return;
            }
            for (int i = index; i < booksCounter - 1; i++)  // 2 < 4 / 3 < 4 
            {
                books[i] = books[i + 1];
            }
            books[booksCounter - 1] = null;
            booksCounter--;
            Console.WriteLine("Book removed successfuly");
        }

        public void Display()
        {
            for (int i = 0; i < booksCounter; i++)
            {
                Console.WriteLine(books[i].Title);
            }
        }
        public void Borrow(Book book)
        {
            if (borrowedBooksCounter < borrowedBooks.Length)
            {
                borrowedBooks[borrowedBooksCounter] = book;
                borrowedBooksCounter++;
                Console.WriteLine("Book borrowed successfuly");
            }
            else
            {
                Console.WriteLine("Cant borrow books now");
            }
        }
    }
}

