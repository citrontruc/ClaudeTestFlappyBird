# Flappy Bird

A Flappy Bird clone built with .NET 10 and [Raylib-cs](https://github.com/ChrisDill/Raylib-cs).

## Controls

- **Space** — start the game from the menu, flap while playing, restart after game over.
- **Left / Right** — on the menu, cycle through the 7 available bird colors before you start.

Your best score is saved automatically and shown on the menu and game-over screens.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Running the game

```bash
dotnet run --project src/FlappyBird
```

## Building and testing

```bash
dotnet build   # build the solution
dotnet test    # run the xUnit test suite
```

## Project layout

```text
FlappyBird.sln
src/FlappyBird/
  Program.cs          Entry point: window/game loop
  Core/                Gameplay logic (physics, pipes, scoring, state machine) - no rendering
  Rendering/           Draws the bird, pipes, ground, and menu/score/game-over text
tests/FlappyBird.Tests/  Unit tests for everything under Core/
Flappy Bird Assets/    Sprites and backgrounds used by the game
```

## Development tooling

Code style is enforced with [CSharpier](https://csharpier.com), installed as a local dotnet tool:

```bash
dotnet tool restore          # first time only
dotnet csharpier format .    # format all C# files
dotnet csharpier check .     # check formatting without changing files
```

## Credits

Sprites and backgrounds are from a Flappy Bird–inspired asset pack by Megacrash
(`Flappy Bird Assets/readme.txt`), licensed CC0.

## Working on this repo with Claude Code

This repo has [Claude Code](https://claude.com/claude-code) tooling checked in under `.claude/`
and `.mcp.json`. None of it is required to build or run the game — it only matters if you're using
Claude Code to work on this codebase.

- **`CLAUDE.md`** — project conventions for Claude (layout, commands, gameplay/rendering rules).
  Read automatically at the start of a session.
- **`.mcp.json` + `.claude/mcp-servers/csharpier/`** — a small in-repo MCP server (Node,
  `server.mjs`) that exposes a `run_csharpier` tool, so Claude can format/check C# code by calling
  a tool directly instead of shelling out to `dotnet csharpier`. Requires a one-time trust prompt
  the first time Claude Code loads the project after this file was added.
- **`.claude/skills/csharp-review/`** and **`.claude/skills/raylib-game-review/`** — review
  checklists Claude runs after editing C# code: general correctness/style/disposal, and
  Raylib/game-loop specific pitfalls (delta-time usage, texture/sound leaks, update/draw
  separation) respectively.
- **`.claude/agents/code-reviewer.md`** — a subagent bundling both checklists above plus the
  `run_csharpier` tool, for delegating a full review to an isolated context in one step.
