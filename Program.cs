namespace Uni_Lesson_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║       IEnumerable and IEnumerator Demo Application           ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

            while (true)
            {
                DisplayMenu();
                Console.Write("Enter your choice (1-7, or 0 to exit): ");
                
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number.\n");
                    continue;
                }

                Console.WriteLine();

                switch (choice)
                {
                    case 0:
                        Console.WriteLine("Thank you for using the demo application. Goodbye!");
                        return;
                    case 1:
                        IteratorPatternDemo.Run();
                        break;
                    case 2:
                        IEnumerableAndIEnumeratorDemo.Run();
                        break;
                    case 3:
                        ForeachStatementDemo.Run();
                        break;
                    case 4:
                        IteratorsInCSharpDemo.Run();
                        break;
                    case 5:
                        NamedIteratorsDemo.Run();
                        break;
                    case 6:
                        YieldOperatorDemo.Run();
                        break;
                    case 7:
                        RunAllDemos();
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please select a valid option.\n");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static void DisplayMenu()
        {
            Console.WriteLine("Select a demo to run:");
            Console.WriteLine("─────────────────────────────────────────────────────────────");
            Console.WriteLine("1. Iterator Pattern Demo");
            Console.WriteLine("   └─ Classic Iterator Pattern implementation");
            Console.WriteLine();
            Console.WriteLine("2. IEnumerable and IEnumerator Interface Demo");
            Console.WriteLine("   └─ Both generic and non-generic implementations");
            Console.WriteLine();
            Console.WriteLine("3. foreach Statement Demo");
            Console.WriteLine("   └─ How foreach works under the hood");
            Console.WriteLine();
            Console.WriteLine("4. Iterators in C# Demo");
            Console.WriteLine("   └─ Using yield return for easy iteration");
            Console.WriteLine();
            Console.WriteLine("5. Named Iterators Demo");
            Console.WriteLine("   └─ Multiple iteration methods on same collection");
            Console.WriteLine();
            Console.WriteLine("6. Yield Operator Demo");
            Console.WriteLine("   └─ Deep dive into yield return and yield break");
            Console.WriteLine();
            Console.WriteLine("7. Run All Demos");
            Console.WriteLine("   └─ Execute all demonstrations sequentially");
            Console.WriteLine();
            Console.WriteLine("0. Exit");
            Console.WriteLine("─────────────────────────────────────────────────────────────");
        }

        static void RunAllDemos()
        {
            Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    Running All Demos                          ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

            IteratorPatternDemo.Run();
            Console.WriteLine("\n" + new string('═', 65) + "\n");

            IEnumerableAndIEnumeratorDemo.Run();
            Console.WriteLine("\n" + new string('═', 65) + "\n");

            ForeachStatementDemo.Run();
            Console.WriteLine("\n" + new string('═', 65) + "\n");

            IteratorsInCSharpDemo.Run();
            Console.WriteLine("\n" + new string('═', 65) + "\n");

            NamedIteratorsDemo.Run();
            Console.WriteLine("\n" + new string('═', 65) + "\n");

            YieldOperatorDemo.Run();

            Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                  All Demos Completed!                         ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝");
        }
    }
}
