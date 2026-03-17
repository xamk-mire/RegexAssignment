# Regex, Async, and Concurrency Assignment

This exercise combines **regular expressions**, **async/await**, **concurrency**, and **unit testing with mocks** (Moq). You will build a log analyzer that parses log files using regex, reads files asynchronously, processes multiple files concurrently, and is fully testable through dependency injection.

## Objectives

After this exercise, you will be able to:

- Use `System.Text.RegularExpressions` for parsing and validation
- Write async methods and use `Task.WhenAll` for concurrent processing
- Design testable code with interfaces and dependency injection
- Write unit tests using **Moq** to mock `IFileReader` and `ILogger`
- Test async methods with `async Task` test methods

## Exercise Structure

| Part   | Topic                 | Duration   | Type        |
| ------ | --------------------- | ---------- | ----------- |
| PART 1 | RegexHelper (regex)   | 90–120 min | Implement   |
| PART 2 | LogAnalyzerService    | 90–120 min | Implement   |
| PART 3 | Unit tests            | 60–90 min  | Write tests |
| PART 4 | Theory                | 30 min     | Questions   |

---

## Getting Started

### 1. Open the project

**In Visual Studio:**

1. Open `RegexAssignment.slnx`
2. Solution Explorer shows:
   - `LogAnalyzer` – main library (implement here)
   - `LogAnalyzer.Tests` – test project (write tests here)

**From command line:**

```bash
cd RegexAssignment
dotnet build
```

### 2. Log format

All log files use this format:

```
[YYYY-MM-DD HH:mm:ss] LEVEL: Message
```

Example:

```
[2025-03-17 14:30:00] INFO: Application started
[2025-03-17 14:31:00] ERROR: Connection timeout
[2025-03-17 14:32:00] WARNING: High memory usage
```

---

## PART 1: Implement RegexHelper

### Location

`LogAnalyzer/Services/RegexHelper.cs`

### Task 1.1: ParseLogLine

Parse a single log line into a `LogEntry`:

- Use `Regex.Match` with **named groups**: `(?<timestamp>...)`, `(?<level>...)`, `(?<message>...)`
- Pattern idea: `\[(?<timestamp>\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2})\] (?<level>\w+): (?<message>.*)`
- Parse `timestamp` with `DateTime.Parse` or `DateTime.TryParse`
- Return `null` if the line does not match

**Example:**

```csharp
var entry = RegexHelper.ParseLogLine("[2025-03-17 14:30:00] ERROR: Connection timeout");
// entry.Timestamp == new DateTime(2025, 3, 17, 14, 30, 0)
// entry.Level == "ERROR"
// entry.Message == "Connection timeout"
```

### Task 1.2: IsValidEmail

Validate email format with `Regex.IsMatch`:

- Simple pattern: `^[\w.-]+@[\w.-]+\.\w+$`
- Return `true` for valid, `false` for invalid

### Task 1.3: ExtractEmails

Extract all emails from text using `Regex.Matches`:

- Use the same (or similar) email pattern
- Return matches as `IReadOnlyList<string>`

### Task 1.4: ExtractUrls

Extract `http` and `https` URLs:

- Pattern idea: `https?://[\w.-]+(?:\.[\w.-]+)*(?:/\S*)?`

### Task 1.5: ReplacePattern

Replace matches using `Regex.Replace`:

- Support `RegexOptions.IgnoreCase` when `ignoreCase` is true
- Use `new Regex(pattern, options)` for options

### Task 1.6: GetValidLogLines

Filter lines that match the log format:

- Reuse the pattern from `ParseLogLine`
- Use `Regex.IsMatch` for each line
- Return only matching lines

---

## PART 2: Implement LogAnalyzerService

### Location

`LogAnalyzer/Services/LogAnalyzerService.cs`

Uses `IFileReader` and `ILogger` via constructor (dependency injection for testability).

### Task 2.1: ParseLogFileAsync

1. Use `_fileReader.Exists(filePath)` – return empty list if file does not exist
2. Use `await _fileReader.ReadAllTextAsync(filePath, cancellationToken)`
3. Split content by newlines (`\n` or `\r\n`)
4. For each line, call `RegexHelper.ParseLogLine(line)`
5. If `ParseLogLine` returns `null`, call `_logger.Log($"Invalid line: {line}")`
6. Return all parsed entries

### Task 2.2: ProcessMultipleFilesAsync (concurrency)

Process multiple files **concurrently**:

1. Create a task per file: `ParseLogFileAsync(path, cancellationToken)`
2. Use `Task.WhenAll(tasks)` to run in parallel
3. Wrap each task in try-catch so one failing file does not stop others
4. Aggregate results with `SelectMany`

**Example structure:**

```csharp
var tasks = filePaths.Select(async path =>
{
    try
    {
        return await ParseLogFileAsync(path, cancellationToken);
    }
    catch (Exception ex)
    {
        _logger.LogError($"Failed to process {path}", ex);
        return Array.Empty<LogEntry>();
    }
});
var results = await Task.WhenAll(tasks);
return results.SelectMany(r => r).ToList();
```

### Task 2.3: GetLogLevelCountsAsync

1. Call `ParseLogFileAsync` to get entries
2. Group by `Level` and count
3. Return `IReadOnlyDictionary<string, int>`

### Task 2.4: ExtractEmailsFromLogAsync

1. Parse the file
2. For each `LogEntry.Message`, call `RegexHelper.ExtractEmails(message)`
3. Return distinct emails (e.g. with `Distinct()`)

---

## PART 3: Write Unit Tests

### RegexHelperTests

File: `LogAnalyzer.Tests/RegexHelperTests.cs`

Direct unit tests (no mocking). Implement all TODO tests, for example:

- `ParseLogLine_ValidLine_ReturnsLogEntry`
- `ParseLogLine_InvalidFormat_ReturnsNull`
- `IsValidEmail_ValidEmail_ReturnsTrue`
- `IsValidEmail_InvalidEmail_ReturnsFalse`
- `ExtractEmails_TextWithEmails_ReturnsEmails`
- `ExtractUrls_TextWithUrls_ReturnsUrls`
- `ReplacePattern_ValidPattern_ReplacesCorrectly`
- `ReplacePattern_IgnoreCase_ReplacesAllVariants`
- `GetValidLogLines_MixedLines_ReturnsOnlyValid`

### LogAnalyzerServiceTests (with Moq)

File: `LogAnalyzer.Tests/LogAnalyzerServiceTests.cs`

Use `Mock<IFileReader>` and `Mock<ILogger>`.

**Moq setup for async methods:**

```csharp
_fileReaderMock.Setup(x => x.Exists("missing.log")).Returns(false);

_fileReaderMock
    .Setup(x => x.ReadAllTextAsync("test.log", It.IsAny<CancellationToken>()))
    .ReturnsAsync("[2025-03-17 14:30:00] INFO: Test");
```

**Verification:**

```csharp
_loggerMock.Verify(
    x => x.Log(It.Is<string>(s => s.Contains("Invalid"))),
    Times.AtLeastOnce);

_fileReaderMock.Verify(
    x => x.ReadAllTextAsync("test.log", It.IsAny<CancellationToken>()),
    Times.Once);
```

**Async tests:**

```csharp
[Fact]
public async Task ParseLogFileAsync_FileNotFound_ReturnsEmptyList()
{
    _fileReaderMock.Setup(x => x.Exists("nope.log")).Returns(false);

    var result = await _service.ParseLogFileAsync("nope.log");

    Assert.Empty(result);
}
```

Implement all TODO tests in `LogAnalyzerServiceTests.cs`.

---

## Running Tests

```bash
dotnet test
```

**Goal:** All tests pass.

---

## Submission

Submit the entire `RegexAssignment` folder (zipped).

**Checklist:**

- [ ] All code compiles: `dotnet build`
- [ ] All tests pass: `dotnet test`
- [ ] Theory questions answered in `Questions.md`
- [ ] RegexHelper implemented
- [ ] LogAnalyzerService implemented (including async and concurrency)
- [ ] Tests use Moq for `IFileReader` and `ILogger`

---

## Grading Criteria

### Pass

- [ ] RegexHelper: at least `ParseLogLine`, `IsValidEmail`, `ExtractEmails`
- [ ] LogAnalyzerService: at least `ParseLogFileAsync`
- [ ] At least 5 RegexHelper tests passing
- [ ] At least 3 LogAnalyzerService tests with mocks passing

### Good

- [ ] All RegexHelper methods
- [ ] All LogAnalyzerService methods (including `ProcessMultipleFilesAsync`)
- [ ] At least 10 tests passing
- [ ] Theory questions answered

### Excellent

- [ ] Full implementation with edge cases
- [ ] 15+ tests with good coverage
- [ ] Proper use of async/await and `Task.WhenAll`
- [ ] Moq used correctly (Setup, Verify, `It.Is`, `Times`)
- [ ] Clean code and documentation

---

## Useful Links

- [Microsoft: Regular Expressions](https://learn.microsoft.com/en-us/dotnet/standard/base-types/regular-expressions)
- [Regex RegexOptions](https://learn.microsoft.com/en-us/dotnet/api/system.text.regularexpressions.regexoptions)
- [Async/Await](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/)
- [Task.WhenAll](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.whenall)
- [Moq Quickstart](https://github.com/moq/moq4/wiki/Quickstart)
