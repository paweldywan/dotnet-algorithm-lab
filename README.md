# Algorithmic Problems for .NET Interviews and Learning

A small .NET solution for studying common algorithmic patterns through production-style C# implementations, tests, and executable examples. It is designed as ongoing learning material, not as a collection of interview answers to memorize.

## Projects

- `src/AlgorithmicProblems` — reusable implementations with explicit input contracts.
- `tests/AlgorithmicProblems.Tests` — xUnit tests for normal cases, boundaries, and invalid input.
- `examples/AlgorithmicProblems.Examples` — console app demonstrating how to call the library.
- `docs/Algorithm-Guide.md` — problem statements, walkthroughs, complexity, trade-offs, and learning prompts.

## Run it

Requires the .NET 10 SDK.

```powershell
dotnet test AlgorithmicProblems.sln
dotnet run --project examples/AlgorithmicProblems.Examples
```

## Learning path

Read [the algorithm guide](docs/Algorithm-Guide.md) in order. For each problem, try the prompt first, write down assumptions and edge cases, then compare your solution with the implementation and its alternatives. Change a test case and rerun `dotnet test` to check your understanding.

| Problem | Main pattern | Expected time |
|---|---|---:|
| Two Sum | Hash map | O(n) |
| Longest substring without repeats | Sliding window | O(n) |
| Anagram check | Frequency map | O(n) |
| Balanced brackets | Stack | O(n) |
| Binary search | Divide and conquer | O(log n) |
| Merge intervals | Sort and scan | O(n log n) |
| Reverse linked list | Pointer manipulation | O(n) |
| Minimum coin count | Dynamic programming | O(amount × coin types) |
| Unweighted shortest path | Breadth-first search | O(V + E) |

Complexity assumes the usual average-case hash table operations. The guide records important assumptions, including the input ordering, character model, graph direction, and interval convention.
