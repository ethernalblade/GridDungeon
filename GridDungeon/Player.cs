namespace GridDungeon
{
    class Player
    {
        public int Coins { get; private set; } = 0;
        public int HP { get; private set; } = 10;
        public int Row { get; private set; }
        public int Col { get; private set; }
        public bool IsAlive => HP > 0;
        public Player(int startRow, int startCol)
        {
            Row = startRow;
            Col = startCol;
        }


        public void Move(Direction direction, Map map)
        {
            switch (direction)
            {
                case Direction.Up:
                    if (map.MovementValidation(Row, Col, direction))
                    {
                        Row--;
                    }
                    break;
                case Direction.Down:
                    if (map.MovementValidation(Row, Col, direction))
                    {
                        Row++;
                    }
                    break;
                case Direction.Left:
                    if (map.MovementValidation(Row, Col, direction))
                    {
                        Col -= 1;
                    }
                    break;
                case Direction.Right:
                    if (map.MovementValidation(Row, Col, direction))
                    {
                        Col += 1;
                    }
                    break;
            }

        }
        public void AddCoin()
        {
            Coins++;
        }
        public void TakeDamage(int damage)
        {

            if(damage < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(damage), $"{nameof(damage)} cannot be negative");
            }
            HP = Math.Max(HP - damage, 0);


        }

    }
}
