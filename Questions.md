# Regex, Async, and Testing - Theory Questions

Answer the questions directly in this file. Write your answers in the `ANSWER:` sections.

---

## 1. Regular Expressions

### 1.1 What is a regular expression?

Explain in your own words: What is a regular expression and what is it used for?

**ANSWER:**


### 1.2 Regex.Match vs Regex.Matches

What is the difference between `Regex.Match()` and `Regex.Matches()`? When would you use each?

**ANSWER:**


### 1.3 Named capture groups

In the pattern `\[(?<timestamp>\d{4}-\d{2}-\d{2})\]`, what does `(?<timestamp>...)` mean? How do you access the captured value after a match?

**ANSWER:**


### 1.4 RegexOptions

What does `RegexOptions.IgnoreCase` do? Give an example where it is useful.

**ANSWER:**


---

## 2. Async and Await

### 2.1 What is async/await?

Explain in your own words: What problem does async/await solve? Why not use synchronous methods for file I/O?

**ANSWER:**


### 2.2 async Task vs Task

What is the difference between `async Task DoWork()` and `Task DoWork()`? When would you use each?

**ANSWER:**


### 2.3 CancellationToken

What is a `CancellationToken` and why is it useful in async methods?

**ANSWER:**


---

## 3. Concurrency

### 3.1 Task.WhenAll

What does `Task.WhenAll(tasks)` do? How does it differ from awaiting each task one by one?

**ANSWER:**


### 3.2 Concurrency vs Parallelism

Briefly explain the difference between concurrency and parallelism. Is `Task.WhenAll` concurrent, parallel, or both?

**ANSWER:**


### 3.3 Error handling with Task.WhenAll

When using `Task.WhenAll` with multiple tasks, what happens if one task throws an exception? How can you handle failures in individual tasks?

**ANSWER:**


---

## 4. Mocking and Unit Testing

### 4.1 Why mock IFileReader?

Why did we use an `IFileReader` interface instead of calling `File.ReadAllTextAsync` directly in `LogAnalyzerService`? Give at least 2 reasons.

**ANSWER:**


### 4.2 Setup vs Verify in Moq

Explain the difference between:
- `mock.Setup(x => x.Method()).Returns(value)`
- `mock.Verify(x => x.Method(), Times.Once)`

When would you use each?

**ANSWER:**


### 4.3 Testing async methods

When writing a test for an async method like `ParseLogFileAsync`, what is important about the test method signature? Show the correct pattern.

**ANSWER:**


### 4.4 It.IsAny<T>()

What does `It.IsAny<CancellationToken>()` do in a Moq setup? Why would you use it instead of a specific value?

**ANSWER:**


---

## 5. Dependency Injection

### 5.1 Constructor injection

In `LogAnalyzerService`, dependencies are passed via the constructor. What are the benefits of this approach for testing?

**ANSWER:**


### 5.2 Analyze the design

Look at this alternative design:

```csharp
public class LogAnalyzerService
{
    public async Task<List<LogEntry>> ParseLogFileAsync(string path)
    {
        var content = await File.ReadAllTextAsync(path);  // Direct call!
        // ...
    }
}
```

What are the testability problems with this approach?

**ANSWER:**


---

## Submission

When you have answered all questions:
1. Save this file
2. Submit it as part of the assignment package
