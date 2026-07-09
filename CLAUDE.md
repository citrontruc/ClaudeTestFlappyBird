# FlappyBird

A Flappy Bird clone built with .NET 10 and [Raylib-cs](https://github.com/ChrisDill/Raylib-cs).

## Gameplay

- Space: start from the menu, flap while playing, restart after game over.
- Left/Right on the menu: cycle the bird's color (`GameCore.SelectNextBirdColor()` /
  `SelectPreviousBirdColor()`, 7 colors from `Assets/Player/StyleBird1/Bird1-1..7.png`). Only has
  an effect while `Phase == Menu`; the choice persists across restarts.
- Menu → Playing → GameOver state machine, driven by `GameCore.PressJump()`.
- High score persists across runs at `%LocalAppData%/FlappyBird/highscore.txt`
  (`HighScoreStore.DefaultFilePath()`).

## Layout

```text
FlappyBird.sln
src/FlappyBird/
  Program.cs               Entry point: Raylib window/loop, wires Core + Rendering together
  Core/                     Pure gameplay logic, no Raylib dependency, unit-testable
    GameCore.cs             Menu/Playing/GameOver state machine, pipe spawning, scoring, collisions
    BirdState.cs            Gravity/jump physics
    PipePair.cs             Scrolling pipe obstacle + collision rects
    GameConfig.cs           Tunable constants (gravity, speeds, gap size, screen size, ...)
    HighScoreStore.cs       Load/save high score to a text file
    Rect.cs                 Plain AABB used for collision (independent of Raylib's Rectangle)
    GamePhase.cs            Menu / Playing / GameOver enum
  Rendering/                Raylib-specific drawing, thin layer over Core
    BirdRenderer.cs         Animates + draws the bird sprite sheet
    TilesetRenderer.cs      Draws pipes and the scrolling ground
    Hud.cs                  Menu/score/game-over text overlays
tests/FlappyBird.Tests/    xUnit tests for everything under Core/
Flappy Bird Assets/        Source art (backgrounds, tiles/pipes, bird sprites)
```

Assets are not duplicated into `src/`. `FlappyBird.csproj` copies `Flappy Bird Assets/`
to the build output under `Assets/` (see the `None Include` item with `CopyToOutputDirectory`),
so code loads textures via `Path.Combine(AppContext.BaseDirectory, "Assets", ...)`.

## Commands

- Build: `dotnet build`
- Run the game: `dotnet run --project src/FlappyBird`
- Run tests: `dotnet test`
- Restore local tools (CSharpier): `dotnet tool restore`
- Format code: `dotnet csharpier format .`
- Check formatting without changing files: `dotnet csharpier check .`

These CSharpier commands are also exposed to Claude as an MCP tool — see "Code review" below.

## Conventions

- Gameplay logic lives in `Core/` and must stay free of Raylib types/calls so it can be unit
  tested without a window (see `GameCoreTests`, `BirdStateTests`, `PipePairTests`). Rendering code
  lives in `Rendering/` and only reads from `Core/` — it never mutates game state.
- Use `Raylib.GetFrameTime()` (delta time) for any movement/physics, never assume a fixed frame rate.
- Every `LoadTexture`/`LoadSound`/`LoadFont` needs a matching `Unload*` call, done before
  `Raylib.CloseWindow()`. Load once at startup or on scene entry, not per-frame.
- Avoid allocations inside the main game loop (`Update`/`Draw`) — they cause GC pauses that show up
  as stutter.
- Menu/game-over text must have enough contrast against the sky-blue background — check new text
  colors against `Color.SkyBlue`, not just against black/white mockups.

## Code review

- `run_csharpier` — an MCP **tool** (not a skill) that formats or checks C# code with
  [CSharpier](https://csharpier.com), a local dotnet tool (see `.config/dotnet-tools.json`). It's
  served by the `csharpier-tool` MCP server defined in `.mcp.json`, implemented at
  `.claude/mcp-servers/csharpier/server.mjs` using `tool()` + `createSdkMcpServer()` from
  `@anthropic-ai/claude-agent-sdk`, hosted over stdio. Takes `mode: "format" | "check"` and an
  optional `paths` array to scope the run. Claude sees it as `mcp__csharpier-tool__run_csharpier`.
- `csharp-review` (skill) — general C# correctness, nullability, resource disposal, naming,
  redundant code. Calls the `run_csharpier` tool first to auto-fix formatting, then does a manual
  pass on everything formatting can't catch.
- `raylib-game-review` (skill) — game-loop specific pitfalls: delta-time usage, texture/sound
  leaks, update/draw separation, per-frame allocations, collision correctness.
- `code-reviewer` (subagent, `.claude/agents/code-reviewer.md`) — a self-contained reviewer that
  combines both checklists above and calls the `run_csharpier` tool itself. Dispatch to it (via the
  Agent/Task tool) when you want the review done in an isolated context instead of inline.

Run `csharp-review` and/or `raylib-game-review` after making non-trivial changes to game code —
both pull in formatting via the `run_csharpier` tool automatically. The `code-reviewer` subagent is
the equivalent one-shot option when you'd rather delegate the whole review.
