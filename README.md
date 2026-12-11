# File Handling in C# — Practice Project

Runnable examples and hands-on exercises for **file handling in C# (`System.IO`)**, from collections in memory to files and folders on disk.

> 🎬 Companion to the video **"File Handling in C# – Complete Beginner Guide"** — every demo here matches a chapter of the video.
> _Add your YouTube link here once it's published._

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4) ![C#](https://img.shields.io/badge/C%23-12-239120)

## What's inside

```
CSharpFileHandlingPractice/
├── src/
│   ├── FileHandling.Demos/          ← console app: 12 runnable demos (one per topic)
│   └── FileHandling.Exercises/      ← 10 practice exercises with TODOs
│       └── Solutions/               ← reference solutions (try first!)
└── tests/
    └── FileHandling.Exercises.Tests/  ← 25 xUnit tests that check your exercises
```

## Topics covered

| # | Demo | Video chapter | Key classes / members |
|---|------|---------------|-----------------------|
| 1 | Collections | Collections in C# | `List<T>`, `Dictionary<K,V>`, `Queue<T>`, `Stack<T>` |
| 2 | FileStream | What is a Stream · FileStream Class | `FileStream`, `FileMode`, `FileAccess`, `Seek`, `Position` |
| 3 | using | The using statement | `using`, `try/finally`, `Dispose()` |
| 4 | StreamReader & StreamWriter | StreamReader and StreamWriter | `WriteLine`, `append: true`, `ReadLine` |
| 5 | File class | File Class | `WriteAllLines`, `AppendAllText`, `ReadAllLines`, `ReadLines`, `Copy`, `Move`, `Delete` |
| 6 | TextWriter & TextReader | TextWriter and TextReader | polymorphism with `Console.Out`, `StreamWriter`, `StringWriter` |
| 7 | BinaryWriter & BinaryReader | BinaryWriter and BinaryReader | byte layout, same order in/out |
| 8 | StringWriter & StringReader | StringWriter and StringReader | text in memory, CSV parsing |
| 9 | FileInfo | FileInfo Class | `Length`, `Extension`, `CopyTo`, `MoveTo`, `Refresh()` |
| 10 | DirectoryInfo | DirectoryInfo Class | `Create`, `CreateSubdirectory`, `GetFiles`, `SearchOption` |
| 11 | Best practices | Best practices | `Path.Combine`, specific exceptions |
| 12 | Mini project | Mini project | save a `List<Student>` to CSV and load it back |

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download) (or newer)
- Any editor: Visual Studio, VS Code (C# Dev Kit) or JetBrains Rider

## Run the demos

```bash
dotnet run --project src/FileHandling.Demos
```

Pick a number from the menu, or run without the menu:

```bash
dotnet run --project src/FileHandling.Demos -- 7      # just demo 7
dotnet run --project src/FileHandling.Demos -- all    # every demo
```

All demo files are created inside a `playground` folder next to the app
(`src/FileHandling.Demos/bin/Debug/net8.0/playground`), so nothing else on your disk is touched.
Open that folder after a run to see the real files each demo produced.

## Practice with the exercises

1. Open [`src/FileHandling.Exercises/FileExercises.cs`](src/FileHandling.Exercises/FileExercises.cs) and [`StudentRepository.cs`](src/FileHandling.Exercises/StudentRepository.cs).
2. Replace each `throw new NotImplementedException();` with your code (each method has hints).
3. Run the tests:

   ```bash
   dotnet test
   ```

   At the start all 25 tests fail — your goal is to make them all green. ✅

| # | Exercise | Practises |
|---|----------|-----------|
| 1 | `CountLines` | `StreamReader.ReadLine` |
| 2 | `AppendLine` | `StreamWriter` with `append: true` |
| 3 | `CopyAsUppercase` | `File.ReadAllText` / `WriteAllText` |
| 4 | `SaveScores` / `LoadScores` | saving and loading a `Dictionary` |
| 5 | `SaveSettings` / `LoadSettings` | `BinaryWriter` / `BinaryReader` |
| 6 | `BuildReport` | `StringWriter` |
| 7 | `GetTotalSize` | `DirectoryInfo` + `SearchOption.AllDirectories` |
| 8 | `FindLargestFile` | `DirectoryInfo.GetFiles` + `FileInfo.Length` |
| 9 | `TryReadAllText` | `FileNotFoundException`, `DirectoryNotFoundException` |
| 10 | `StudentRepository` | mini project: add / list / remove students, saved after every change |

Run a single exercise's tests, e.g. exercise 5:

```bash
dotnet test --filter "FullyQualifiedName~Ex05"
```

### Stuck? Peek at the solutions

Reference answers are in [`src/FileHandling.Exercises/Solutions`](src/FileHandling.Exercises/Solutions).
They are switched off by default. To run the tests against them instead of your code:

```bash
dotnet test -p:DefineConstants=SOLUTIONS
```

## Cheat sheet — which class should I use?

| I want to… | Use |
|---|---|
| Read or write a small file quickly | `File` |
| Work with text line by line, or a big file | `StreamReader` / `StreamWriter` |
| Have full control over raw bytes | `FileStream` |
| Store numbers and values compactly | `BinaryReader` / `BinaryWriter` |
| Work with text that never touches the disk | `StringReader` / `StringWriter` |
| Write one method for any text source | `TextReader` / `TextWriter` |
| Get the size, dates and details of one file | `FileInfo` |
| Create, list or delete folders | `DirectoryInfo` |

## Good habits

1. Wrap streams in `using`, so files are closed even when an exception is thrown.
2. Build paths with `Path.Combine`, never with hand-typed backslashes.
3. Catch specific exceptions (`FileNotFoundException`, `UnauthorizedAccessException`, `IOException`).
4. `File.Exists` is a hint, not a promise: keep your `try/catch`.

## Ideas to go further

- Add a console menu to `StudentRepository` (add / list / delete / search).
- Save the students as JSON with `System.Text.Json` instead of CSV.
- Watch a folder for changes with `FileSystemWatcher`.
- Read and write files asynchronously with `File.ReadAllTextAsync` and `StreamReader.ReadLineAsync`.
