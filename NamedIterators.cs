using System.Collections;

namespace Uni_Lesson_8
{
    /// <summary>
    /// Demonstrates named iterators - properties and methods that return IEnumerable
    /// Named iterators provide different ways to iterate over a collection
    /// </summary>
    public class NamedIteratorsDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Named Iterators Demo ===\n");

            var team = new Team("Development Team");
            team.AddMember("Alice", "Senior Developer");
            team.AddMember("Bob", "Junior Developer");
            team.AddMember("Charlie", "Team Lead");
            team.AddMember("Diana", "QA Engineer");

            Console.WriteLine("1. Default iteration (All members):");
            foreach (var member in team)
            {
                Console.WriteLine($"  - {member}");
            }

            Console.WriteLine("\n2. Named iterator - Reverse order:");
            foreach (var member in team.Reverse)
            {
                Console.WriteLine($"  - {member}");
            }

            Console.WriteLine("\n3. Named iterator - Filtered by role:");
            foreach (var developer in team.GetByRole("Developer"))
            {
                Console.WriteLine($"  - {developer}");
            }

            Console.WriteLine("\n4. Multiple named iterators on a custom class:");
            var library = new Library();
            library.AddBook("The Hobbit", "Fantasy", 1937);
            library.AddBook("1984", "Science Fiction", 1949);
            library.AddBook("To Kill a Mockingbird", "Fiction", 1960);
            library.AddBook("Dune", "Science Fiction", 1965);
            library.AddBook("Harry Potter", "Fantasy", 1997);

            Console.WriteLine("\nAll books:");
            foreach (var book in library.AllBooks)
            {
                Console.WriteLine($"  • {book}");
            }

            Console.WriteLine("\nBooks by genre (Fantasy):");
            foreach (var book in library.GetBooksByGenre("Fantasy"))
            {
                Console.WriteLine($"  • {book}");
            }

            Console.WriteLine("\nBooks published after 1960:");
            foreach (var book in library.GetBooksAfterYear(1960))
            {
                Console.WriteLine($"  • {book}");
            }

            Console.WriteLine("\n5. Named iterators with Range class:");
            var range = new CustomRange(1, 10);
            
            Console.WriteLine("Forward:");
            foreach (int num in range.Forward)
            {
                Console.Write($"{num} ");
            }
            
            Console.WriteLine("\n\nBackward:");
            foreach (int num in range.Backward)
            {
                Console.Write($"{num} ");
            }
            
            Console.WriteLine("\n\nEven numbers:");
            foreach (int num in range.EvenNumbers)
            {
                Console.Write($"{num} ");
            }
            
            Console.WriteLine("\n\nOdd numbers:");
            foreach (int num in range.OddNumbers)
            {
                Console.Write($"{num} ");
            }

            Console.WriteLine("\n");
        }
    }

    public class TeamMember
    {
        public string Name { get; set; }
        public string Role { get; set; }

        public TeamMember(string name, string role)
        {
            Name = name;
            Role = role;
        }

        public override string ToString() => $"{Name} ({Role})";
    }

    public class Team : IEnumerable<TeamMember>
    {
        private readonly List<TeamMember> _members = new List<TeamMember>();
        public string TeamName { get; set; }

        public Team(string teamName)
        {
            TeamName = teamName;
        }

        public void AddMember(string name, string role)
        {
            _members.Add(new TeamMember(name, role));
        }

        // Default iterator
        public IEnumerator<TeamMember> GetEnumerator()
        {
            return _members.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // Named iterator property - Reverse order
        public IEnumerable<TeamMember> Reverse
        {
            get
            {
                for (int i = _members.Count - 1; i >= 0; i--)
                {
                    yield return _members[i];
                }
            }
        }

        // Named iterator method - Filter by role
        public IEnumerable<TeamMember> GetByRole(string role)
        {
            foreach (var member in _members)
            {
                if (member.Role.Contains(role, StringComparison.OrdinalIgnoreCase))
                {
                    yield return member;
                }
            }
        }

        // Named iterator method - Get first N members
        public IEnumerable<TeamMember> GetFirst(int count)
        {
            int returned = 0;
            foreach (var member in _members)
            {
                if (returned >= count)
                    yield break; // Exit iterator
                
                yield return member;
                returned++;
            }
        }
    }

    public class LibraryBook
    {
        public string? Title { get; set; }
        public string Genre { get; set; }
        public int Year { get; set; }

        public override string ToString() => $"{Title} ({Genre}, {Year})";
    }

    public class Library
    {
        private readonly List<LibraryBook> _books = new List<LibraryBook>();

        public void AddBook(string title, string genre, int year)
        {
            _books.Add(new LibraryBook { Title = title, Genre = genre, Year = year });
        }

        // Named iterator property
        public IEnumerable<LibraryBook> AllBooks
        {
            get
            {
                foreach (var book in _books)
                {
                    yield return book;
                }
            }
        }

        // Named iterator method - by genre
        public IEnumerable<LibraryBook> GetBooksByGenre(string genre)
        {
            foreach (var book in _books)
            {
                if (book.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase))
                {
                    yield return book;
                }
            }
        }

        // Named iterator method - by year
        public IEnumerable<LibraryBook> GetBooksAfterYear(int year)
        {
            foreach (var book in _books)
            {
                if (book.Year > year)
                {
                    yield return book;
                }
            }
        }
    }

    public class CustomRange
    {
        private readonly int _start;
        private readonly int _end;

        public CustomRange(int start, int end)
        {
            _start = start;
            _end = end;
        }

        public IEnumerable<int> Forward
        {
            get
            {
                for (int i = _start; i <= _end; i++)
                {
                    yield return i;
                }
            }
        }

        public IEnumerable<int> Backward
        {
            get
            {
                for (int i = _end; i >= _start; i--)
                {
                    yield return i;
                }
            }
        }

        public IEnumerable<int> EvenNumbers
        {
            get
            {
                for (int i = _start; i <= _end; i++)
                {
                    if (i % 2 == 0)
                        yield return i;
                }
            }
        }

        public IEnumerable<int> OddNumbers
        {
            get
            {
                for (int i = _start; i <= _end; i++)
                {
                    if (i % 2 != 0)
                        yield return i;
                }
            }
        }
    }
}
