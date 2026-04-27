# IEnumerable and IEnumerator Demo Project

This project demonstrates key concepts of iteration in C# through comprehensive examples covering IEnumerable, IEnumerator, and related patterns.

## ?? Topics Covered

### 1. Iterator Pattern (`1_IteratorPattern.cs`)
- Classic Iterator design pattern implementation
- Custom iterator and aggregate interfaces
- Manual iteration control
- Example: Book collection with custom iterator

**Key Concepts:**
- Separating iteration logic from collection
- IIterator and IAggregate interfaces
- Manual state management

### 2. IEnumerable and IEnumerator (`2_IEnumerableAndIEnumerator.cs`)
- Non-generic IEnumerable and IEnumerator interfaces
- Generic IEnumerable<T> and IEnumerator<T> interfaces
- Manual implementation of both versions
- Example: Music playlist collection

**Key Concepts:**
- GetEnumerator() method
- MoveNext(), Current, and Reset()
- Generic vs non-generic implementations
- IDisposable pattern

### 3. foreach Statement (`3_ForeachStatement.cs`)
- How foreach works internally
- Compiler transformation of foreach
- Using break and continue with foreach
- Nested foreach loops
- Example: Number collection with logging

**Key Concepts:**
- Syntactic sugar for IEnumerable
- Automatic disposal
- Control flow in loops

### 4. Iterators in C# (`4_IteratorsInCSharp.cs`)
- Using yield return to simplify iteration
- Lazy evaluation demonstration
- Complex iteration logic
- Multiple yield points
- Example: Fibonacci sequence, weather data

**Key Concepts:**
- yield return keyword
- Lazy evaluation
- State machine generation by compiler
- Deferred execution

### 5. Named Iterators (`5_NamedIterators.cs`)
- Multiple iteration methods on same collection
- Iterator properties vs methods
- Filtered iteration
- Reverse iteration
- Example: Team members, library books, custom ranges

**Key Concepts:**
- IEnumerable-returning properties
- IEnumerable-returning methods
- Multiple iteration strategies
- Method parameters for filtering

### 6. Yield Operator (`6_YieldOperator.cs`)
- Deep dive into yield return
- yield break for early termination
- State preservation between yields
- Infinite sequences
- Resource cleanup with try-finally
- Example: Data processing pipeline, pagination

**Key Concepts:**
- yield return vs yield break
- State machine behavior
- Exception handling in iterators
- Infinite sequences
- Nested iterators

## ?? Running the Demo

The project includes an interactive menu system. When you run the application, you can:

1. Run individual demos (1-6)
2. Run all demos sequentially (option 7)
3. Exit the application (option 0)

### Build and Run
```bash
dotnet build
dotnet run
```

## ?? Learning Path

Recommended order to understand the concepts:

1. **Start with Iterator Pattern** - Understand the fundamental pattern
2. **Move to IEnumerable/IEnumerator** - See .NET's built-in iteration interfaces
3. **Explore foreach** - Learn how C# simplifies iteration
4. **Learn Iterators with yield** - Discover how to easily create iterators
5. **Study Named Iterators** - See multiple iteration strategies
6. **Master Yield Operator** - Deep dive into advanced scenarios

## ?? Key Takeaways

- **IEnumerable** provides a standard way to iterate over collections
- **IEnumerator** maintains iteration state
- **foreach** is syntactic sugar that uses IEnumerable/IEnumerator
- **yield return** simplifies creating iterators without manual state management
- **Lazy evaluation** means iterators only execute when values are requested
- **Named iterators** allow multiple ways to iterate the same collection

## ?? Practical Applications

- Creating custom collection types
- Implementing pagination systems
- Building data processing pipelines
- Generating infinite sequences (like Fibonacci)
- Filtering and transforming data lazily
- Reading large files line-by-line efficiently

## ?? Notes

- All demos include console output to show execution flow
- Examples progress from simple to complex
- Each file is self-contained and can be studied independently
- Code includes detailed comments explaining concepts

## ?? Requirements

- .NET 8.0 or higher
- C# 12.0

## ?? License

Educational purposes - feel free to use and modify for learning.
