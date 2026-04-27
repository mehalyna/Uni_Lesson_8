using System.Collections;

namespace Uni_Lesson_8
{
    /// <summary>
    /// Demonstrates how the foreach statement works with IEnumerable
    /// foreach is syntactic sugar that uses IEnumerable/IEnumerator under the hood
    /// </summary>
    public class ForeachStatementDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== foreach Statement Demo ===\n");

            var numbers = new NumberCollection(1, 2, 3, 4, 5);

            Console.WriteLine("1. Using foreach statement:");
            foreach (int number in numbers)
            {
                Console.Write($"{number} ");
            }
            Console.WriteLine();

            Console.WriteLine("\n2. What foreach does behind the scenes:");
            IEnumerator<int> enumerator = numbers.GetEnumerator();
            try
            {
                while (enumerator.MoveNext())
                {
                    int number = enumerator.Current;
                    Console.Write($"{number} ");
                }
                Console.WriteLine();
            }
            finally
            {
                enumerator?.Dispose();
            }

            Console.WriteLine("\n3. foreach with custom collection:");
            var colors = new ColorCollection();
            colors.AddColor("Red");
            colors.AddColor("Green");
            colors.AddColor("Blue");

            foreach (var color in colors)
            {
                Console.WriteLine($"  Color: {color}");
            }

            Console.WriteLine("\n4. foreach with break and continue:");
            var range = new NumberCollection(1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
            Console.WriteLine("Even numbers less than 8:");
            foreach (int num in range)
            {
                if (num >= 8)
                    break; // Exit the loop
                if (num % 2 != 0)
                    continue; // Skip odd numbers
                Console.Write($"{num} ");
            }
            Console.WriteLine();

            Console.WriteLine("\n5. Nested foreach:");
            var matrix = new int[][] 
            { 
                new int[] { 1, 2, 3 }, 
                new int[] { 4, 5, 6 }, 
                new int[] { 7, 8, 9 } 
            };
            
            Console.WriteLine("Matrix:");
            foreach (var row in matrix)
            {
                foreach (var value in row)
                {
                    Console.Write($"{value,3} ");
                }
                Console.WriteLine();
            }

            Console.WriteLine();
        }
    }

    public class NumberCollection : IEnumerable<int>
    {
        private readonly int[] _numbers;

        public NumberCollection(params int[] numbers)
        {
            _numbers = numbers;
        }

        public IEnumerator<int> GetEnumerator()
        {
            Console.WriteLine("  [GetEnumerator() called]");
            return new NumberEnumerator(_numbers);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class NumberEnumerator : IEnumerator<int>
    {
        private readonly int[] _numbers;
        private int _position = -1;

        public NumberEnumerator(int[] numbers)
        {
            _numbers = numbers;
        }

        public int Current
        {
            get
            {
                if (_position < 0 || _position >= _numbers.Length)
                    throw new InvalidOperationException();
                return _numbers[_position];
            }
        }

        object IEnumerator.Current => Current;

        public bool MoveNext()
        {
            _position++;
            return _position < _numbers.Length;
        }

        public void Reset()
        {
            _position = -1;
        }

        public void Dispose()
        {
            // Nothing to dispose
        }
    }

    public class ColorCollection : IEnumerable<string>
    {
        private readonly List<string> _colors = new List<string>();

        public void AddColor(string color) => _colors.Add(color);

        public IEnumerator<string> GetEnumerator()
        {
            return _colors.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
