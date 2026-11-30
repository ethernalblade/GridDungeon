namespace GridDungeon
{
    class Map
    {
        private string[] map;
        private char[,] area;
        private bool[,] visibleArea;
        private int coinsCount;
        public int CoinsCount => coinsCount;
        private bool doorIsOpen;
        private int visionRadius;
        public Map(string path)
        {
            map = File.ReadAllLines(path);
            area = new char[map.Length, map[0].Length];
            visibleArea = new bool[map.Length, map[0].Length];
            coinsCount = 0;
            doorIsOpen = false;
            visionRadius = 2;
            for (int i = 0; i < map.Length; i++)
            {
                for (int j = 0; j < map[i].Length; j++)
                {
                    area[i, j] = map[i][j];
                    if (area[i, j] == 'M')
                    {
                        coinsCount++;
                    }
                    visibleArea[i, j] = false;
                }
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
                        Console.Write("@");
                        Console.Write(' ');
                    }
                    else
                    {
                        if (!visibleArea[i, j])
                        {
                            Console.Write('?');
                            Console.Write(' ');
                        }
                        else
                        {
                            if (area[i, j] == 'T')
                            {
                                Console.Write('.');
                                Console.Write(' ');
                            }
                            else if (area[i, j] == 'D' && doorIsOpen)
                            {
                                Console.Write('O');
                                Console.Write(' ');
                            }
                            else
                            {
                                Console.Write(area[i, j]);
                                Console.Write(' ');
                            }
                        }

                    }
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
                    if (row < map.Length - 1 && IsWalkable(row + 1, col))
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
                    if (col < map[0].Length - 1 && IsWalkable(row, col + 1))
                    {
                        result = true;
                    }
                    break;
            }

            return result;
        }
        public char StepOn(int row, int col)
        {
            char result = ' ';
            if (area[row, col] == 'M')
            {
                area[row, col] = '.';
                result = 'm';
            }
            else if (area[row, col] == 'T')
            {
                area[row, col] = '*';
                result = 't';
            }
            else if (area[row, col] == 'D')
            {
                if (doorIsOpen)
                {
                    result = 'd';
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
            return area[row, col] != '#' && (area[row, col] != 'D' || doorIsOpen);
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

    }
}
