using System;
using System.Collections.Generic;
using System.Text;

namespace exercises2.Book_Class
{
    public class LIbrary
    {
        public string Name { get; set; }
        public string Location { get; set; }

        internal List<Book> listOfBooks = new List<Book>();

        public void AddBook(string title, string author)
        {
            Book book = new Book();
            book.Title = title;
            book.Author = author;

            listOfBooks.Add(book);
        }

        public void CheckOut(string title)
        {
            Book? book = listOfBooks.FirstOrDefault(b => string.Equals(b.Title, title, StringComparison.OrdinalIgnoreCase));

            if(book != null)
            {
                book.IsAvailable = true;
                book.CheckOutTime = DateTime.Now;

                Console.WriteLine("Checked Out");
                Console.WriteLine($"Check Time : {book.CheckOutTime}");
            }
            else
            {
                Console.WriteLine("Book Is Not Inavailable");
            }

        }

        public void Return(string title)
        {
            Book? book = listOfBooks.FirstOrDefault(b => string.Equals(b.Title, title, StringComparison.OrdinalIgnoreCase));

            if (book != null)
            {
                book.IsAvailable = true;
                book.ReturnTime = DateTime.Now;

                Console.WriteLine("Returned");
                Console.WriteLine($"Return Time : {book.ReturnTime}");
            }
            else
            {
                Console.WriteLine("Book Is Not Checed Out At First Place");
            }
        }
        public void DisplayInfo()
        {
            foreach(Book book in listOfBooks)
            {
                Console.WriteLine(book.Title);
                Console.WriteLine(book.Author); 
                Console.WriteLine(book.IsAvailable);
                Console.WriteLine(book.CheckOutTime);
                Console.WriteLine(book.ReturnTime);
            }
        }
    }
}
