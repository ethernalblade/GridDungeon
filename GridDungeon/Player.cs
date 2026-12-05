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
            if (map.MovementValidation(Row, Col, direction))
            {
                switch (direction)
                {
                    case Direction.Up:
                        Row--;
                        break;
                    case Direction.Down:
                        Row++;
                        break;
                    case Direction.Left:
                        Col--;
                        break;
                    case Direction.Right:
                        Col++;
                        break;
                }
            }

        }
        public void AddCoin()
        {
            Coins++;
        }
        public void TakeDamage(int damage)
        {

            if (damage < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(damage), $"{nameof(damage)} cannot be negative");
            }
            HP = Math.Max(HP - damage, 0);


        }

    }
}
