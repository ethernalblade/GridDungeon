# GridDungeon

A small text-based maze game for the console, written in C# (.NET).
Explore a foggy maze, collect all the coins, avoid the hidden traps and find the door.

![GridDungeon gameplay](docs/GridDungeon.gif)

## Gameplay

- Collect **all coins**. When you pick up the last one, the door opens. Walk into it to go to the next level.
- After the last level you win the game.
- You start each level with **10 HP**. Every trap costs 1 HP. At 0 HP you lose.
- Traps are **hidden**. A trap you stepped on is marked with `*` and does not hurt again.
- **Fog of war:** you only see a small area around you. Explored cells stay visible.
- After a win or a loss you can play again or quit.

| Symbol | Meaning |
|--------|---------|
| `@` | Player |
| `#` | Wall |
| `.` | Floor (hidden traps look the same) |
| `M` | Coin |
| `D` / `O` | Closed door / open door |
| `*` | Triggered trap |
| `?` | Not explored yet |

**Controls:** `W` `A` `S` `D` or arrow keys to move, `Esc` to quit.

## How to run

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download) or newer.

```
git clone https://github.com/ethernalblade/GridDungeon.git
cd GridDungeon
dotnet run --project GridDungeon
```

## Tests

The game rules are covered by unit tests (xUnit): map validation, coins, traps, doors, walls and map edges, and the player.

```
dotnet test
```

## Map files

Levels are text files in `GridDungeon/maps/` named `level1.txt`, `level2.txt`, and so on.
The game plays them in order. To add a level, put the next numbered file in the folder.

One character per cell:
`.` floor, `#` wall, `M` coin, `T` hidden trap, `D` door, `S` player start.

Rules: all lines have the same length, and the map has exactly one `S`, at least one `M` and at least one `D`.
A map without coins is an error (a door that is open from the start would make the level pointless).

The game checks the file before it starts. If something is wrong, it prints a message
(with the line and column where possible) and exits instead of crashing.

## Project structure

```
GridDungeon/
├── GridDungeon.slnx
├── README.md
├── docs/
│   └── GridDungeon.gif
├── GridDungeon/
│   ├── Program.cs        game loop, input, levels, win/lose, "play again"
│   ├── Map.cs            loads and checks the map file, keeps the level state, draws it
│   ├── Player.cs         position, HP, coins, movement
│   ├── Tile.cs           types of map cells
│   ├── Direction.cs      Up, Down, Left, Right
│   ├── StepResult.cs     what happens when the player steps on a cell
│   └── maps/
│       ├── level1.txt
│       └── level2.txt
└── GridDungeon.Tests/
    ├── MapTests.cs
    └── PlayerTests.cs
```

## Roadmap

- [x] v1: playable maze with coins, traps and HP
- [x] v2: split the code into classes (`Map`, `Player`)
- [x] v3: hidden traps, fog of war, bigger map
- [x] v4: load maps from text files
- [x] v5: `Tile` enum, map file validation, start position read from the map
- [x] v6: game loop split into methods, `Esc` quits immediately
- [x] v7: unit tests for `Map` and `Player`
- [x] v8: several levels (one map file each)

Maybe later:

- [ ] chests, inventory and items
- [ ] enemies and turn-based combat

## Known limitations

- `Map` does several jobs at once: it reads and checks the file, keeps the state and draws itself. It could be split into a loader, the map and a renderer.
- HP and coins are reset on every level.
- `Program.cs` is not covered by tests.

## About

Learning project. I am learning C# and building this game step by step.
