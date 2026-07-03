---
name: csharp-review
description: Review C# code changes in this project for correctness, nullability, resource disposal, naming, and redundant/dead code. Use after writing or editing any .cs file, before considering the change done.
---

# C# code review

## Formatting (automated, run first)

Before doing any manual review, call the `run_csharpier` MCP tool (from the `csharpier-tool`
server defined in `.mcp.json`, appears as `mcp__csharpier-tool__run_csharpier`) with
`mode: "format"` to catch whitespace/layout issues mechanically instead of by eye. Include any
files it reformatted in your summary. Do not hand-fix formatting/whitespace issues that CSharpier
would fix automatically — call the tool instead, and spend the manual review below on things it
can't check.

If the tool isn't available (server not connected), fall back to running
`dotnet tool restore && dotnet csharpier format .` directly.

## Manual review

Review the diff (or the specified files) against these checks. Report findings as a short list
of file:line references with a one-line explanation each. Do not restate what the code already
makes obvious from naming.

## Correctness

- Off-by-one errors, inverted conditions, wrong operator (`&&` vs `||`).
- Null-reference risk: dereferencing a value that can be null without a check, ignoring a
  nullable-enabled warning.
- Mutating a collection while iterating it.
- Integer overflow/underflow or unintended integer division where float division was meant.
- Exceptions swallowed silently (empty catch blocks) or caught more broadly than needed.

## Resource management

- Every `IDisposable` (streams, `Raylib` textures/sounds/fonts handled elsewhere by the
  raylib-game-review skill, other unmanaged wrappers) is disposed or unloaded on every code path,
  including exception paths. Prefer `using` declarations.

## Naming & style

- Names describe intent, not implementation (`playerVelocity` not `v2`).
- Consistent with the rest of the codebase: PascalCase for types/methods/public members,
  camelCase for locals/parameters, `_camelCase` for private fields.
- No commented-out code left behind.

## Simplification

- Duplicate logic that should be a shared method.
- Overly defensive code guarding against states that cannot occur given the call sites.
- Unnecessary abstraction (interfaces/classes with a single implementation and no test-double need).
- Dead code: unused methods, fields, usings, parameters.

## Output

For each finding: `path/to/file.cs:LINE — one-sentence issue and suggested fix`.
If nothing meaningful is found, say so plainly instead of inventing minor nitpicks.
