using System;

namespace BookClass
{
    public class Book
    {
        private string title;
        private int pages;
        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public int Pages
        {
            get { return pages; }
            set
            {
                if (value < 1 || value > 5000)
                    throw new ArgumentException("Страниц должно быть от 1 до 5000");
                pages = value;
            }
        }
        public Book(string title, int pages)
        {
            Title = title;
            Pages = pages;
        }

        public Book(string title) : this(title, 15)
        {
        }

        public Book() : this("Без названия", 1)
        {
        }
        public void Read()
        {
            Console.WriteLine($"Читаю книгу \"{title}\", страниц: {pages}.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Book book1 = new Book("Война и мир", 1200);
            Book book2 = new Book("Преступление и наказание");
            Book book3 = new Book();
            book1.Read();
            book2.Read();
            book3.Read();
            try
            {
                Book invalidBook = new Book("Неверная книга", 0);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}