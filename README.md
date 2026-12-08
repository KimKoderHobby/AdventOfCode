# Advent of Code (C#)

ASP.NET Core API where each day's solution is exposed as a Swagger endpoint.

## Solving a day

Every day (1-12) already has a class in `Solutions/` (`Day01.cs` ... `Day12.cs`).
Implement `Part1` and `Part2` there:

- `input` is the puzzle input as a single string, with `\n` line endings and no trailing newline.
- Return the answer as any type (`int`, `long`, `string`, ...).

Each day gets two endpoints in Swagger: `POST /dayNN/part1` and `POST /dayNN/part2`.
Paste your puzzle input (or an example) into the request body and execute.
The response contains the answer and how long it took:

```json
{ "day": 1, "part": 1, "answer": "42", "elapsedMs": 0.31 }
```

## Running

```
dotnet run
```

Then open http://localhost:5099/swagger. Restart after code changes.

## Debugging in VS Code

Requires the C# extension (or C# Dev Kit). The launch and build configuration is in `.vscode/`.

1. Stop any instance started with `dotnet run` (it holds port 5099 and locks the build output).
2. Set a breakpoint in a `DayNN.cs` file.
3. Open **Run and Debug**, pick **AdventOfCode** and press **F5**.
   The app builds, starts under the debugger and opens Swagger in your browser.
4. Call the day's endpoint from Swagger - execution stops at your breakpoint.

Tip: to break where an exception is thrown, tick **User-Unhandled Exceptions** under Breakpoints in the Run and Debug panel.

## Notes

- The project sets `UseAppHost=false`, so it runs through `dotnet.exe` rather than a generated `AdventOfCode.exe`
  (corporate Defender rules can block freshly built executables).
