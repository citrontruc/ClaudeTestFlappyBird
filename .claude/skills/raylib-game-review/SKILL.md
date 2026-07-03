---
name: raylib-game-review
description: Review game-loop and Raylib-cs specific code in this project (Update/Draw logic, asset loading, input handling, collision) for game-programming pitfalls. Use after changes to Program.cs or any gameplay/rendering code, in addition to the general csharp-review skill.
---

# Raylib / game-loop review

This project uses Raylib-cs for rendering, input, and audio inside a classic
poll-input → update → draw → present loop. Review changed gameplay/rendering code against
these game-specific pitfalls (in addition to general C# correctness, covered by the
`csharp-review` skill).

## Frame-rate independence

- Any movement, timers, or physics must scale by `Raylib.GetFrameTime()` (delta time), not
  assume a fixed frame rate. Flag hardcoded per-frame increments (e.g. `y += 2;` in an Update
  method) that should be `y += speed * deltaTime;`.
- `Raylib.SetTargetFPS` caps the frame rate but does not guarantee it — code must not rely on
  every frame taking exactly the same time.

## Resource lifecycle

- Every `Raylib.LoadTexture`/`LoadSound`/`LoadMusicStream`/`LoadFont` has a matching
  `Unload*` call before the program exits or the resource goes out of scope. Flag loads inside
  the per-frame Update/Draw path — textures and sounds should be loaded once (startup or scene
  entry), not every frame, or they leak GPU/audio resources.
- `Raylib.CloseWindow()` (and `CloseAudioDevice()` if audio is used) is called on exit, after
  all resources are unloaded.

## Update/draw separation

- Draw calls (`BeginDrawing`/`DrawTexture`/etc.) must not mutate game state. State changes belong
  in the update phase, reads/rendering in the draw phase.
- Input polling (`IsKeyPressed`, `IsKeyDown`, etc.) belongs in Update, not scattered into Draw.

## Performance

- No allocations (new arrays/lists/strings, LINQ, boxing) inside the per-frame Update/Draw path —
  they cause GC pauses visible as stutter. Pre-allocate and reuse buffers instead.
- Avoid loading files or doing I/O inside the game loop.

## Gameplay correctness

- Collision checks use the correct bounds (sprite size vs hitbox, considering any scaling) and
  are evaluated every frame the objects can overlap — not skipped or short-circuited incorrectly.
- Game-state transitions (menu → playing → game-over) have no dead ends: every fail/win condition
  reaches the intended next state.

## Output

For each finding: `path/to/file.cs:LINE — one-sentence issue and suggested fix`.
If nothing meaningful is found, say so plainly instead of inventing minor nitpicks.
