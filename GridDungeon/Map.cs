namespace GridDungeon
{
    class Map
    {
        private Tile[,] area;
        private bool[,] visibleArea;
        public int StartRow { get; private set; }
        public int StartCol { get; private set; }
        private int coinsCount = 0;
        private bool doorIsOpen = false;
        private const int visionRadius = 2;
        public Map(string path)
        {
            if(!File.Exists(path))
            {
                throw new FileNotFoundException($"Map file not found: {path}");
            }
            string[] map = File.ReadAllLines(path);
            if(map.Length == 0 || map[0].Length == 0)
            {
                throw new InvalidDataException("Map file is empty or invalid.");
            }
            area = new Tile[map.Length, map[0].Length];
            visibleArea = new bool[map.Length, map[0].Length];
            int expectedLength = map[0].Length;
            bool isThereDoor = false;
            int playerCount = 0;
            for (int i = 0; i < map.Length; i++)
            {
                if (map[i].Length != expectedLength)
                {
                        throw new InvalidDataException($"Inconsistent line lengths in map file. {expectedLength} expected, but got {map[i].Length} at line {i+1}");
                }
                for (int j = 0; j < map[i].Length; j++)
                {
                    area[i, j] = ParseTile(map[i][j], i + 1, j + 1);
                    if(area[i, j] == Tile.Start)
                    {
                        StartRow = i;
                        StartCol = j;
                        playerCount++;
                    }
                    if (area[i, j] == Tile.Coin)
                    {
                        coinsCount++;
                    }
                    if (area[i, j] == Tile.Door)
                    {
                        isThereDoor = true;
                    }
                    visibleArea[i, j] = false;
                }
            }
            if(coinsCount == 0)
            {
                throw new InvalidDataException("Map must contain at least one coin (M).");
            }
            if(!isThereDoor)
            {
                throw new InvalidDataException("Map must contain at least one door (D).");
            }
            if(playerCount != 1)
            {
                throw new InvalidDataException("Map must contain exactly one player start position (S).");
            }

        }

        public void AreaDrawer(int row, int col)
        {
            for (int i = 0; i < area.GetLength(0); i++)
            {
                for (int j = 0; j < area.GetLength(1); j++)
                {
                    if (i == row && j == col)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write('@');
                    }
                    else if (!visibleArea[i, j])
                    {
                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                        Console.Write('?');
                    }
                    else
                    {
                        Console.ForegroundColor = TileToColor(area[i, j]);
                        Console.Write(TileToChar(area[i, j]));
                    }
                    Console.ResetColor();
                    Console.Write(' ');
                }
                Console.WriteLine();
            }
        }
        public bool MovementValidation(int row, int col, Direction direction)
        {
            bool result = false;
            switch (direction)
            {
                case Direction.Up:
                    if (row > 0 && IsWalkable(row - 1, col))
                    {
                        result = true;
                    }
                    break;
                case Direction.Down:
                    if (row < area.GetLength(0) - 1 && IsWalkable(row + 1, col))
                    {
                        result = true;
                    }
                    break;
                case Direction.Left:
                    if (col > 0 && IsWalkable(row, col - 1))
                    {
                        result = true;
                    }
                    break;
                case Direction.Right:
                    if (col < area.GetLength(1) - 1 && IsWalkable(row, col + 1))
                    {
                        result = true;
                    }
                    break;
            }

            return result;
        }
        public StepResult StepOn(int row, int col)
        {
            StepResult result = StepResult.None;
            if (area[row, col] == Tile.Coin)
            {
                area[row, col] = Tile.Empty;
                result = StepResult.CoinCollected;
            }
            else if (area[row, col] == Tile.Trap)
            {
                area[row, col] = Tile.TriggeredTrap;
                result = StepResult.TrapTriggered;
            }
            else if (area[row, col] == Tile.Door)
            {
                if (doorIsOpen)
                {
                    result = StepResult.ExitReached;
                }
            }
            return result;
        }
        public void Reveal(int row, int col)
        {
            for (int i = 0; i < area.GetLength(0); i++)
            {
                for (int j = 0; j < area.GetLength(1); j++)
                {
                    if (Math.Abs(i - row) <= visionRadius && Math.Abs(j - col) <= visionRadius)
                    {

                        visibleArea[i, j] = true;
                    }
                }
            }
        }
        bool IsWalkable(int row, int col)
        {
            return area[row, col] != Tile.Wall && (area[row, col] != Tile.Door || doorIsOpen);
        }
        public bool OpenDoor(int coins)
        {
            if (coins == coinsCount)
            {
                doorIsOpen = true;
                return true;
            }
            return false;
        }
        private static Tile ParseTile(char c, int line, int column)
        {
            switch (c)
            {
                case '.': return Tile.Empty;
                case '#': return Tile.Wall;
                case 'M': return Tile.Coin;
                case 'T': return Tile.Trap;
                case 'D': return Tile.Door;
                case 'S': return Tile.Start;
                default:
                    throw new InvalidDataException(
                        $"Unknown character '{c}' at line {line}, column {column}");
            }
        }
        private char TileToChar(Tile tile)
        {
            switch (tile)
            {
                case Tile.Wall: return '#';
                case Tile.Coin: return 'M';
                case Tile.TriggeredTrap: return '*';
                case Tile.Door: return doorIsOpen ? 'O' : 'D';
                default: return '.';   
            }

        }
        private ConsoleColor TileToColor(Tile tile)
        {
            switch (tile)
            {
                case Tile.Wall: return ConsoleColor.Gray;
                case Tile.Coin: return ConsoleColor.Yellow;
                case Tile.TriggeredTrap: return ConsoleColor.Red;
                case Tile.Door: return doorIsOpen ? ConsoleColor.Green : ConsoleColor.DarkYellow;
                default: return ConsoleColor.DarkGray;   
            }
        }

    }
}
