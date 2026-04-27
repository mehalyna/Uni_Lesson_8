using System.Collections;

namespace Uni_Lesson_8
{
    /// <summary>
    /// Demonstrates the Iterator Pattern implementation
    /// The Iterator Pattern provides a way to access elements of a collection sequentially
    /// without exposing its underlying representation
    /// </summary>
    public class IteratorPatternDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Iterator Pattern Demo ===\n");

            var library = new BookCollection();
            library.AddBook(new Book("C# in Depth", "Jon Skeet"));
            library.AddBook(new Book("Clean Code", "Robert Martin"));
            library.AddBook(new Book("Design Patterns", "Gang of Four"));

            Console.WriteLine("Iterating through books:");
            var iterator = library.CreateIterator();
            while (iterator.HasNext())
            {
                var book = iterator.Next();
                Console.WriteLine($"  - {book.Title} by {book.Author}");
            }

            Console.WriteLine();
        }
    }

    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
        }

        public override string ToString() => $"{Title} by {Author}";
    }

    // Iterator Interface
    public interface IIterator<T>
    {
        bool HasNext();
        T Next();
        void Reset();
    }

    // Concrete Iterator
    public class BookIterator : IIterator<Book>
    {
        private readonly List<Book> _books;
        private int _position = -1;

        public BookIterator(List<Book> books)
        {
            _books = books;
        }

        public bool HasNext()
        {
            return _position < _books.Count - 1;
        }

        public Book Next()
        {
            _position++;
            return _books[_position];
        }

        public void Reset()
        {
            _position = -1;
        }
    }

    // Aggregate Interface
    public interface IBookCollection
    {
        IIterator<Book> CreateIterator();
        void AddBook(Book book);
    }

    // Concrete Aggregate
    public class BookCollection : IBookCollection
    {
        private readonly List<Book> _books = new List<Book>();

        public void AddBook(Book book)
        {
            _books.Add(book);
        }

        public IIterator<Book> CreateIterator()
        {
            return new BookIterator(_books);
        }
    }
}
