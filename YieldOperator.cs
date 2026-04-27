using System.Collections;

namespace Uni_Lesson_8
{
    /// <summary>
    /// Demonstrates the yield operator in detail
    /// yield return - returns an element and suspends execution
    /// yield break - terminates the iteration
    /// </summary>
    public class YieldOperatorDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Yield Operator Demo ===\n");

            Console.WriteLine("1. yield return - Basic usage:");
            foreach (var fruit in GetFruits())
            {
                Console.WriteLine($"  ?? {fruit}");
            }

            Console.WriteLine("\n2. yield break - Early termination:");
            foreach (var num in GetNumbersUntilNegative())
            {
                Console.WriteLine($"  Number: {num}");
            }

            Console.WriteLine("\n3. yield in conditional statements:");
            foreach (var num in GetPositiveNumbers(new[] { 5, -3, 8, -1, 10, 2 }))
            {
                Console.WriteLine($"  Positive: {num}");
            }

            Console.WriteLine("\n4. yield with try-finally (resource cleanup):");
            foreach (var line in ReadLinesWithCleanup())
            {
                Console.WriteLine($"  > {line}");
            }

            Console.WriteLine("\n5. State machine demonstration:");
            var counter = GetCounterWithState();
            var enumerator = counter.GetEnumerator();
            
            Console.WriteLine("  First call:");
            enumerator.MoveNext();
            Console.WriteLine($"  Value: {enumerator.Current}");
            
            Console.WriteLine("  Second call:");
            enumerator.MoveNext();
            Console.WriteLine($"  Value: {enumerator.Current}");
            
            Console.WriteLine("  Third call:");
            enumerator.MoveNext();
            Console.WriteLine($"  Value: {enumerator.Current}");

            Console.WriteLine("\n6. yield with infinite sequences:");
            Console.WriteLine("  Infinite sequence (taking first 10):");
            int count = 0;
            foreach (var num in GenerateInfiniteSequence())
            {
                Console.Write($"{num} ");
                if (++count >= 10)
                    break;
            }
            Console.WriteLine();

            Console.WriteLine("\n7. yield with complex data processing:");
            var processor = new DataProcessor();
            foreach (var result in processor.ProcessData(new[] { 1, 2, 3, 4, 5 }))
            {
                Console.WriteLine($"  {result}");
            }

            Console.WriteLine("\n8. Nested iterators with yield:");
            foreach (var item in GetNestedData())
            {
                Console.WriteLine($"  ? {item}");
            }

            Console.WriteLine("\n9. yield return with exceptions:");
            try
            {
                foreach (var value in GetValuesWithValidation())
                {
                    Console.WriteLine($"  Valid value: {value}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ? Exception caught: {ex.Message}");
            }

            Console.WriteLine("\n10. Practical example - Paginated data:");
            var paginator = new DataPaginator<string>(
                new[] { "Item1", "Item2", "Item3", "Item4", "Item5", "Item6", "Item7" }, 
                pageSize: 3
            );
            
            int pageNum = 1;
            foreach (var page in paginator.GetPages())
            {
                Console.WriteLine($"  Page {pageNum++}:");
                foreach (var item in page)
                {
                    Console.WriteLine($"    - {item}");
                }
            }

            Console.WriteLine();
        }

        // Basic yield return
        static IEnumerable<string> GetFruits()
        {
            yield return "Apple";
            yield return "Banana";
            yield return "Orange";
            yield return "Grape";
        }

        // yield break example
        static IEnumerable<int> GetNumbersUntilNegative()
        {
            int[] numbers = { 1, 2, 3, -5, 4, 5 };
            
            foreach (var num in numbers)
            {
                if (num < 0)
                {
                    Console.WriteLine("  (Encountered negative number, stopping iteration)");
                    yield break; // Stop iteration completely
                }
                yield return num;
            }
        }

        // yield with conditional
        static IEnumerable<int> GetPositiveNumbers(int[] numbers)
        {
            foreach (var num in numbers)
            {
                if (num > 0)
                {
                    yield return num;
                }
                // No yield for negative numbers - they are skipped
            }
        }

        // yield with try-finally
        static IEnumerable<string> ReadLinesWithCleanup()
        {
            Console.WriteLine("  [Opening resource]");
            
            try
            {
                yield return "First line";
                yield return "Second line";
                yield return "Third line";
            }
            finally
            {
                Console.WriteLine("  [Cleaning up resource]");
            }
        }

        // Demonstrating state machine
        static IEnumerable<string> GetCounterWithState()
        {
            Console.WriteLine("  State 1: Starting");
            yield return "First";
            
            Console.WriteLine("  State 2: Middle");
            yield return "Second";
            
            Console.WriteLine("  State 3: Ending");
            yield return "Third";
        }

        // Infinite sequence
        static IEnumerable<int> GenerateInfiniteSequence()
        {
            int counter = 1;
            while (true)
            {
                yield return counter++;
            }
        }

        // Nested data with yield
        static IEnumerable<string> GetNestedData()
        {
            yield return "Level 1 - Start";
            
            foreach (var item in GetSubLevel())
            {
                yield return $"  {item}";
            }
            
            yield return "Level 1 - End";
        }

        static IEnumerable<string> GetSubLevel()
        {
            yield return "Level 2 - Item A";
            yield return "Level 2 - Item B";
        }

        // yield with validation
        static IEnumerable<int> GetValuesWithValidation()
        {
            yield return 10;
            yield return 20;
            yield return 30;
            
            throw new InvalidOperationException("Validation failed at position 4");
            
            yield return 40; // This will never be reached
        }
    }

    public class DataProcessor
    {
        public IEnumerable<ProcessedResult> ProcessData(int[] data)
        {
            Console.WriteLine("  [Starting data processing pipeline]");
            
            foreach (var item in data)
            {
                // Simulate processing step 1
                var step1 = item * 2;
                
                // Simulate processing step 2
                var step2 = step1 + 10;
                
                // Simulate processing step 3
                var final = step2.ToString();
                
                yield return new ProcessedResult
                {
                    Original = item,
                    Processed = final,
                    Stage = "Complete"
                };
            }
            
            Console.WriteLine("  [Processing pipeline finished]");
        }
    }

    public class ProcessedResult
    {
        public int Original { get; set; }
        public string Processed { get; set; }
        public string Stage { get; set; }

        public override string ToString() => $"Original: {Original} ? Processed: {Processed} (Stage: {Stage})";
    }

    public class DataPaginator<T>
    {
        private readonly T[] _data;
        private readonly int _pageSize;

        public DataPaginator(T[] data, int pageSize)
        {
            _data = data;
            _pageSize = pageSize;
        }

        public IEnumerable<IEnumerable<T>> GetPages()
        {
            for (int i = 0; i < _data.Length; i += _pageSize)
            {
                yield return GetPage(i, _pageSize);
            }
        }

        private IEnumerable<T> GetPage(int startIndex, int pageSize)
        {
            for (int i = startIndex; i < startIndex + pageSize && i < _data.Length; i++)
            {
                yield return _data[i];
            }
        }
    }
}
