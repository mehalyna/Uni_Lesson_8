# Quick Reference Guide - IEnumerable and IEnumerator

## Interface Definitions

### IEnumerable<T>
```csharp
public interface IEnumerable<T>
{
    IEnumerator<T> GetEnumerator();
}
```

### IEnumerator<T>
```csharp
public interface IEnumerator<T> : IDisposable
{
    T Current { get; }
    bool MoveNext();
    void Reset();
}
```

## Common Patterns

### 1. Implementing IEnumerable Manually
```csharp
public class MyCollection<T> : IEnumerable<T>
{
    private List<T> items = new List<T>();
    
    public IEnumerator<T> GetEnumerator()
    {
        return new MyEnumerator(items);
    }
    
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
```

### 2. Using yield return (Simple!)
```csharp
public IEnumerable<int> GetNumbers()
{
    yield return 1;
    yield return 2;
    yield return 3;
}
```

### 3. Named Iterator Property
```csharp
public IEnumerable<T> Reverse
{
    get
    {
        for (int i = items.Count - 1; i >= 0; i--)
            yield return items[i];
    }
}
```

### 4. Named Iterator Method
```csharp
public IEnumerable<T> Where(Func<T, bool> predicate)
{
    foreach (var item in items)
    {
        if (predicate(item))
            yield return item;
    }
}
```

### 5. Using yield break
```csharp
public IEnumerable<int> GetUntilNegative(int[] numbers)
{
    foreach (var num in numbers)
    {
        if (num < 0)
            yield break; // Stop iteration
        yield return num;
    }
}
```

## When to Use What

| Scenario | Recommendation |
|----------|---------------|
| Simple iteration over existing collection | Use `yield return` |
| Complex state management needed | Manual IEnumerator implementation |
| Multiple iteration strategies | Named iterators (properties/methods) |
| Need to stop iteration early | Use `yield break` |
| Infinite sequences | Use `yield return` with `while(true)` |
| Need resource cleanup | Use try-finally with yield |

## Common Pitfalls

? **DON'T**: Try to use yield return inside try-catch
```csharp
// This won't compile
public IEnumerable<int> Bad()
{
    try {
        yield return 1; // ERROR!
    }
    catch { }
}
```

? **DO**: Use try-finally for cleanup
```csharp
public IEnumerable<string> Good()
{
    try {
        yield return "value";
    }
    finally {
        // Cleanup code
    }
}
```

? **DON'T**: Assume immediate execution
```csharp
var data = GetData(); // Not executed yet!
// Execution starts when you enumerate:
foreach (var item in data) { } // Now it executes
```

? **DO**: Remember lazy evaluation
```csharp
// Use ToList() if you need immediate execution
var data = GetData().ToList();
```

## Performance Tips

1. **Lazy Evaluation**: Iterators with yield are evaluated lazily
   - Items generated only when requested
   - Can save memory with large datasets

2. **Avoid Multiple Enumeration**: 
   ```csharp
   var data = GetExpensiveData();
   
   // BAD: Enumerates twice
   int count = data.Count();
   var first = data.First();
   
   // GOOD: Enumerate once
   var list = data.ToList();
   int count = list.Count;
   var first = list.First();
   ```

3. **Use IEnumerable<T> over IEnumerable**:
   - Avoids boxing/unboxing
   - Type-safe
   - Better performance

## File Organization in This Project

| File | Purpose | Complexity |
|------|---------|------------|
| `1_IteratorPattern.cs` | Classic pattern | ??? |
| `2_IEnumerableAndIEnumerator.cs` | .NET interfaces | ???? |
| `3_ForeachStatement.cs` | How foreach works | ?? |
| `4_IteratorsInCSharp.cs` | Using yield | ?? |
| `5_NamedIterators.cs` | Multiple strategies | ??? |
| `6_YieldOperator.cs` | Advanced yield | ????? |

## Additional Resources

- [Microsoft Docs - Iterators](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/iterators)
- [C# Language Specification - Iterators](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/classes#iterators)
- [LINQ - Built on IEnumerable](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/linq/)
