using System.Collections;

namespace Uni_Lesson_8
{
    /// <summary>
    /// Demonstrates C# iterators using yield return
    /// Iterators allow you to create IEnumerable implementations without manually writing IEnumerator
    /// </summary>
    public class IteratorsInCSharpDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Iterators in C# Demo ===\n");

            Console.WriteLine("1. Simple iterator with yield return:");
            foreach (int number in GetNumbers())
            {
                Console.Write($"{number} ");
            }
            Console.WriteLine();

            Console.WriteLine("\n2. Iterator with filtering:");
            foreach (int even in GetEvenNumbers(1, 10))
            {
                Console.Write($"{even} ");
            }
            Console.WriteLine();

            Console.WriteLine("\n3. Fibonacci sequence iterator:");
            foreach (int fib in GenerateFibonacci(10))
            {
                Console.Write($"{fib} ");
            }
            Console.WriteLine();

            Console.WriteLine("\n4. Iterator with complex logic:");
            var weather = new WeatherDataProvider();
            foreach (var day in weather.GetWeeklyForecast())
            {
                Console.WriteLine($"  {day}");
            }

            Console.WriteLine("\n5. Lazy evaluation demonstration:");
            Console.WriteLine("Creating iterator (no execution yet)...");
            var lazyNumbers = GetNumbersWithLogging();
            
            Console.WriteLine("Starting iteration:");
            foreach (int num in lazyNumbers)
            {
                Console.WriteLine($"  Received: {num}");
                if (num >= 3)
                {
                    Console.WriteLine("  Breaking early...");
                    break; // Notice that iteration stops when we break
                }
            }

            Console.WriteLine("\n6. Iterator with multiple yield points:");
            foreach (string step in GetProcessSteps())
            {
                Console.WriteLine($"  ? {step}");
            }

            Console.WriteLine();
        }

        // Simple iterator method
        static IEnumerable<int> GetNumbers()
        {
            yield return 1;
            yield return 2;
            yield return 3;
            yield return 4;
            yield return 5;
        }

        // Iterator with logic
        static IEnumerable<int> GetEvenNumbers(int start, int end)
        {
            for (int i = start; i <= end; i++)
            {
                if (i % 2 == 0)
                {
                    yield return i;
                }
            }
        }

        // Fibonacci iterator
        static IEnumerable<int> GenerateFibonacci(int count)
        {
            int a = 0, b = 1;
            
            for (int i = 0; i < count; i++)
            {
                yield return a;
                int temp = a;
                a = b;
                b = temp + b;
            }
        }

        // Iterator demonstrating lazy evaluation
        static IEnumerable<int> GetNumbersWithLogging()
        {
            Console.WriteLine("  [Yielding 1]");
            yield return 1;
            
            Console.WriteLine("  [Yielding 2]");
            yield return 2;
            
            Console.WriteLine("  [Yielding 3]");
            yield return 3;
            
            Console.WriteLine("  [Yielding 4]");
            yield return 4;
            
            Console.WriteLine("  [Yielding 5]");
            yield return 5;
        }

        // Iterator with multiple yield points
        static IEnumerable<string> GetProcessSteps()
        {
            yield return "Initialize system";
            yield return "Load configuration";
            yield return "Connect to database";
            yield return "Validate user credentials";
            yield return "Start main process";
            yield return "Cleanup and exit";
        }
    }

    public class WeatherDataProvider
    {
        private readonly Random _random = new Random();
        private readonly string[] _conditions = { "Sunny", "Cloudy", "Rainy", "Windy", "Stormy" };

        public IEnumerable<WeatherDay> GetWeeklyForecast()
        {
            string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
            
            foreach (var day in days)
            {
                yield return new WeatherDay
                {
                    Day = day,
                    Temperature = _random.Next(15, 30),
                    Condition = _conditions[_random.Next(_conditions.Length)]
                };
            }
        }

        public IEnumerable<int> GetHourlyTemperatures()
        {
            int baseTemp = 20;
            
            for (int hour = 0; hour < 24; hour++)
            {
                // Simulate temperature changes throughout the day
                int variation = (int)(Math.Sin(hour * Math.PI / 12) * 5);
                yield return baseTemp + variation;
            }
        }
    }

    public class WeatherDay
    {
        public string Day { get; set; }
        public int Temperature { get; set; }
        public string Condition { get; set; }

        public override string ToString() => $"{Day}: {Temperature}°C, {Condition}";
    }
}
