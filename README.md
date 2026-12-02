# GridDungeon

A small text-based maze game for the console, written in C# (.NET).
Explore a foggy maze, collect all the coins, avoid the hidden traps and find the door.

## Gameplay

- Collect **all coins**. When you pick up the last one, the door opens.
- Walk into the open door to win.
- You start with **10 HP**. Every trap costs you 1 HP. If your HP reaches 0, you lose.
- Traps are **hidden**. When you step on one, it is marked with `*` and does not hurt again.
- **Fog of war:** you only see a small area around you. Cells you have already explored stay visible.
- After a win or a loss you can start a new game or quit.

| Symbol | Meaning |
|--------|---------|
| `@`    | Player |
| `#`    | Wall |
| `.`    | Floor |
| `M`    | Coin |
| `D`    | Closed door (blocks your way) |
| `O`    | Open door (walk in to win) |
| `*`    | Triggered trap |
| `?`    | Not explored yet |

Hidden traps and the start cell look like normal floor.

## Controls

| Key | Action |
|-----|--------|
| `W` / `↑` | Move up |
| `S` / `↓` | Move down |
| `A` / `←` | Move left |
| `D` / `→` | Move right |
| `Esc` | Quit |

## How to run

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download) or newer.

```
git clone https://github.com/ethernalblade/GridDungeon.git
cd GridDungeon
dotnet run --project GridDungeon
```

The files from `maps/` are copied next to the executable automatically when you build.

## Map file format

Levels are plain text files in `GridDungeon/maps/`. One character is one cell.

| Symbol | Meaning |
|--------|---------|
| `.` | Floor |
| `#` | Wall |
| `M` | Coin |
| `T` | Hidden trap |
| `D` | Door (opens when all coins are collected) |
| `S` | Player start position |

Rules:

- All lines must have the same length.
- The map must contain **exactly one** `S`, **at least one** `M` and **at least one** `D`.
- A map **without coins is an error**, not a map with an open door. I chose this because a door that is open from the start makes the level pointless.
- Only the symbols above are allowed. Symbols the game uses for drawing (`O`, `*`, `?`, `@`) are not valid in a file.

The game checks the file before it starts. If something is wrong, it prints a message and exits instead of crashing:

| Problem | Message |
|---------|---------|
| File does not exist | says that the file was not found and shows the path |
| Empty file | says that the map is empty |
| Lines of different length | shows the expected length and the line number |
| Unknown character (for example `X`) | shows the character, the line and the column |
| No `S`, or more than one | says that exactly one start position is required |
| No `M` | says that at least one coin is required |
| No `D` | says that at least one door is required |

The player's start position is the `S` cell in the file, so moving `S` moves the player without any code changes.

## Project structure

```
GridDungeon/
├── GridDungeon.slnx
├── README.md
└── GridDungeon/
    ├── GridDungeon.csproj
    ├── Program.cs
    ├── Map.cs
    ├── Player.cs
    ├── Tile.cs
    ├── Directions.cs
    └── maps/
        ├── level1.txt
        └── level2.txt
```

| File | Responsibility |
|------|----------------|
| `Program.cs` | Game loop, keyboard input, win/lose check, "play again" question, error messages for bad map files |
| `Map.cs` | Loads and checks the map file, keeps the state of one level (cells, door, fog of war), checks moves, handles coins and hidden traps, draws the map |
| `Player.cs` | Player state (position, HP, coins) and movement |
| `Tile.cs` | The types of map cells (`Empty`, `Wall`, `Coin`, `Trap`, `TriggeredTrap`, `Door`, `Start`) |
| `Directions.cs` | The four movement directions (`Up`, `Down`, `Left`, `Right`) used by `Player` and `Map` |
| `maps/level1.txt`, `maps/level2.txt` | The level data |

`Map` is a normal class: every `Map` object has its own state, so two maps loaded from two files do not affect each other.
Inside the program the map stores `Tile` values, not characters. Characters are used only when reading the file and when drawing.

## Roadmap

Planned ideas, the order may change:

- [x] v1: playable maze with coins, traps and HP
- [x] v2: split the code into classes (`Map`, `Player`)
- [x] v3: hidden traps, fog of war, bigger map
- [x] v4: load maps from text files
- [x] v5: cleanup: `Player` properties, `Tile` enum, map validation, start position from the map file
- [ ] v6: split the game loop into methods, fix `Esc` handling, a few unit tests


Maybe later:

- [ ] v8: several levels, moving to the next one after a win
- [ ] v9: chests, inventory and items (item data loaded from files)
- [ ] v10: enemies and turn-based combat

## Known limitations

Things I plan to clean up as I learn more C#:

- `Map` does several jobs at once: it reads and checks the file, keeps the state and draws itself. It could be split into a loader, the map itself and a renderer.
- The game loop is written directly in `Program.cs`. After `Esc` the rest of the turn still runs before the loop ends. I plan to move the loop into methods and fix this.
- The game always loads `level1.txt`. `level2.txt` exists and loads correctly, but there is no level selection or level switching yet.
- `StepOn` returns a `Tile`, and for a trap it returns `TriggeredTrap`, which means "a trap was just triggered". A separate result type would be clearer.
- Trap damage (1 HP), starting HP (10) and the vision radius (2) are fixed values in the code, not settings.
- There are no automated tests yet.
- The map is drawn from the top-left corner of the console, so a map larger than the console window is not drawn correctly.

## About

Learning project. I am learning C# and building this game step by step.
