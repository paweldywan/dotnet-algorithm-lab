# Algorithm Guide

This guide explains the problem, a way to reason about it, the included solution, its complexity, and when alternatives are useful. Implementations are in `src/AlgorithmicProblems`; runnable calls are in `examples/AlgorithmicProblems.Examples`; tests show expected behavior and boundary cases.

## How to study a problem

Before coding, clarify:

1. What does the input represent, and can it be empty or invalid?
2. Are duplicates, ordering, case, and mutation relevant?
3. What should happen when no answer exists?
4. What are the time and space constraints?
5. Which invariant makes the proposed algorithm correct?

After coding, test the smallest input, a typical input, a boundary, and a case that disproves a tempting but incorrect shortcut. In a technical interview, explain the brute-force baseline before optimizing and state the trade-off you are making.

## 1. Two Sum — hash map

**Problem.** Given an integer sequence and a target, return two distinct indices whose values sum to the target, or no result if no pair exists.

**Reasoning.** At each index `i`, the only value that can pair with the current value is `target - numbers[i]`. Keep the first index at which each value appeared. Look up the complement before recording the current value so an element cannot pair with itself. `TryAdd` preserves the earliest index for duplicate values.

**Included contract.** `TwoSum` returns a nullable pair of indices. If multiple pairs exist, it returns the first pair discovered while scanning from left to right. A widened subtraction avoids integer overflow when computing the complement.

**Complexity.** O(n) expected time and O(n) space.

**Alternatives and trade-offs.**
- Checking every pair is O(n²) time and O(1) extra space. It is easy to reason about and can be preferable for tiny inputs or strict memory limits.
- Sorting value/index pairs allows a two-pointer scan in O(n log n), but sorting costs time, needs extra storage if the original sequence must remain unchanged, and needs index bookkeeping.
- A hash map is fast for unsorted data, at the cost of extra memory and average-case rather than worst-case constant-time lookups.

**Practice.** Change the contract to return every unique value pair. Decide how duplicates should be represented before choosing the data structure.

## 2. Longest substring without repeating characters — sliding window

**Problem.** Find the length of the longest contiguous substring in which no character occurs twice.

**Reasoning.** Maintain a window `[windowStart, index]` that contains unique characters. Store each character's last-seen index. When a repeated character is found inside the current window, move the start just past its previous index. Use `Math.Max` so a repeat that occurred before the current window cannot move the start backwards.

**Included contract.** The count is in UTF-16 `char` values, matching C# string indexing; it is not a count of Unicode grapheme clusters. Empty input returns zero.

**Complexity.** O(n) expected time and O(min(n, character-set size)) space.

**Alternatives and trade-offs.**
- A brute-force check of every substring is O(n³) in a direct implementation, or O(n²) with incremental checking. It is useful as a simple oracle for small randomized tests.
- A sliding-window set that removes characters one by one is also O(n) expected time. The last-index map jumps the window farther and avoids repeated removals.
- A fixed array can reduce map overhead when the alphabet is known and bounded (for example, ASCII), but is less general and can encode assumptions that are easy to violate.

**Practice.** If the requirement is user-perceived characters, decide how to handle Unicode normalization and text elements; `char` alone is not sufficient.

## 3. Anagram check — frequency map

**Problem.** Decide whether two strings contain the same characters with the same multiplicities.

**Reasoning.** Unequal lengths cannot be anagrams. Count each character in the first string, then decrement counts for the second. A missing count means the second string contains an unexpected extra character.

**Included contract.** Comparison is ordinal and case-sensitive. Punctuation and whitespace are characters; no normalization is performed.

**Complexity.** O(n) expected time and O(k) space for k distinct characters.

**Alternatives and trade-offs.**
- Sorting both character sequences costs O(n log n) time and may require O(n) storage. It is concise when sorted data is useful elsewhere.
- A fixed frequency array is O(n) time with lower overhead for a defined alphabet, but is not appropriate for arbitrary Unicode text.
- A frequency map is flexible and linear-time, with hashing and memory overhead.

**Practice.** Specify whether the product requirement is case-insensitive, ignores whitespace, or uses Unicode normalization. Apply that policy before counting; do not smuggle it into an algorithm without a requirement.

## 4. Balanced brackets — stack

**Problem.** Determine whether a string containing `()`, `[]`, and `{}` has correctly nested, matched brackets.

**Reasoning.** Every closing bracket must match the most recently opened bracket. Push openers; on a closer, pop and compare. A closer with no opener is invalid, and any leftover opener at the end is invalid.

**Included contract.** Only bracket characters are accepted. Any other character makes the input invalid. The empty string is valid.

**Complexity.** O(n) time and O(n) worst-case space.

**Alternatives and trade-offs.**
- Repeatedly removing adjacent matched pairs is conceptually simple but can take O(n²) time due to repeated scans/copies.
- A stack directly models nested structure and remains linear. A specialized stack of expected closing brackets can avoid storing opener types but has essentially the same complexity.

**Practice.** For a programming-language parser, bracket matching is only one part of syntax. Strings, comments, and escaping must be tokenized so brackets inside them do not count.

## 5. Binary search — sorted input

**Problem.** Find an index of a target in an ascending sorted integer sequence, returning `-1` if it is absent.

**Reasoning.** At each step inspect the midpoint. Because the sequence is sorted, discard the half that cannot contain the target. Continue while the inclusive search range is non-empty. The midpoint formula avoids the overflow risk of `(low + high) / 2`.

**Included contract.** The input must be sorted in ascending order. If duplicates exist, any matching index may be returned. The method accepts `ReadOnlySpan<int>` and allocates no collection.

**Complexity.** O(log n) time and O(1) extra space.

**Alternatives and trade-offs.**
- Linear search is O(n), but works on unsorted input and may be faster for very small collections due to lower constant overhead.
- Recursive binary search has the same asymptotic time but uses O(log n) call-stack space. The iterative version avoids that stack growth.
- Lower-bound search returns the first index at which a value could be inserted; use it when the first duplicate or insertion position matters.

**Practice.** Write a lower-bound variant and test targets below, above, and between values, as well as arrays containing duplicates.

## 6. Merge overlapping intervals — sort and scan

**Problem.** Given closed intervals, combine those that overlap.

**Reasoning.** Sort by start, then end. Keep the current merged interval. If the next start is at most the current end, extend the current end; otherwise, emit the current interval and begin another.

**Included contract.** Intervals are closed (`[start, end]`), so sharing an endpoint counts as overlap. Reversed intervals are rejected. The input is not mutated.

**Complexity.** O(n log n) time due to sorting and O(n) additional space for the sorted copy and result.

**Alternatives and trade-offs.**
- If intervals are already sorted, a single pass is O(n) time and can avoid the sorted copy. Verify or make that precondition explicit.
- In-place sorting can reduce extra storage when mutation is allowed, but couples the algorithm to the caller's data.
- For a stream that cannot be sorted or retained, merging requires stronger ordering assumptions or a different data model; a simple one-pass merge is not generally correct for arbitrary order.

**Practice.** Decide whether adjacent integer ranges such as `[1, 2]` and `[3, 4]` should also merge. That is a domain choice distinct from closed intervals sharing the same endpoint.

## 7. Reverse a singly linked list — pointer manipulation

**Problem.** Reverse the direction of every `Next` link and return the new head.

**Reasoning.** Track `previous`, `current`, and `next`. Save the next node before changing the current link, point current to previous, then advance. Saving `next` first prevents losing access to the rest of the list.

**Included contract.** The operation mutates the nodes in place. A null head returns null.

**Complexity.** O(n) time and O(1) extra space.

**Alternatives and trade-offs.**
- Building a second list preserves the original links but costs O(n) extra nodes and allocations.
- Recursive reversal can be elegant, but uses O(n) call-stack space and risks stack overflow for long lists.
- The iterative in-place approach uses constant auxiliary space, but callers that share the list must account for mutation.

**Practice.** Add a cycle policy before adapting this to untrusted linked structures. The current algorithm assumes a finite acyclic list.

## 8. Minimum coin count — dynamic programming

**Problem.** Given positive coin denominations and an amount, find the minimum number of coins that makes the amount. Return `-1` if it cannot be made.

**Reasoning.** Let `dp[x]` be the fewest coins needed to make amount `x`. Initialize `dp[0] = 0`. For each amount, try every denomination that does not exceed it, using `dp[x - coin] + 1` as a candidate. The recurrence considers all possible last coins, so it finds the optimum even when a greedy choice fails.

**Included contract.** Amount must be non-negative and all denominations positive. The method returns zero for amount zero and `-1` for an unreachable amount.

**Complexity.** O(A × C) time and O(A) space, where A is the amount and C is the number of denominations.

**Alternatives and trade-offs.**
- Greedy selection is fast, but does not produce an optimal answer for arbitrary coin systems (for example, denominations `[1, 3, 4]` and amount `6`).
- Memoized recursion evaluates only reachable subproblems, but adds recursion overhead and can use O(A) stack depth.
- Bottom-up dynamic programming has predictable iteration and avoids recursion; large amounts may make the O(A) memory requirement impractical.

**Practice.** Return the actual coin combination as well as the count. Store the denomination responsible for each improved state, then reconstruct the choices.

## 9. Unweighted shortest path — breadth-first search

**Problem.** Find the fewest edges between two vertices in an unweighted graph.

**Reasoning.** Breadth-first search explores all vertices at distance 0, then distance 1, then distance 2, and so on. The first time a vertex is discovered, its distance is minimal. A queue provides this level-by-level traversal; a distance map also acts as the visited set.

**Included contract.** The graph is a directed adjacency list. Both endpoints must be keys; unknown or unreachable vertices return `-1`. A vertex's adjacency collection may be empty.

**Complexity.** O(V + E) time and O(V) space for the visited distances and queue.

**Alternatives and trade-offs.**
- Depth-first search can determine reachability but does not guarantee the shortest path in an unweighted graph.
- Dijkstra's algorithm handles non-negative weighted edges but incurs priority-queue overhead that BFS does not need.
- Bidirectional BFS can reduce the explored area for large, roughly uniform graphs when reverse edges are available; it adds implementation and graph-access complexity.

**Practice.** Return the path, not just its length, by storing each discovered vertex's predecessor and walking backward from the target.

## Further learning

- Implement a brute-force version first and compare it with the optimized version on generated small inputs.
- Add property-based or randomized tests, especially for duplicates, empty inputs, and boundary values.
- Benchmark only after defining representative input sizes and distributions; asymptotic complexity does not predict every real workload.
- Discuss API contracts, allocations, mutability, and failure behavior alongside Big-O when solving these in C#.
