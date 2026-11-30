    namespace GridDungeon
{
    class Player
    {
        public int Coins { get; private set; } = 0;
        public int HP { get; private set; } = 10;
        public int Row { get; private set; } = 20;
        public int Col { get; private set; } = 0;

        public void Move(string direction)
        {
            switch (direction)
            {
                case "up":
                    if (Map.MovementValidation(Row, Col, direction))
                    {
                        Row--;
                    }
                    break;
                case "down":
                    if (Map.MovementValidation(Row, Col, direction))
                    {
                        Row++;
                    }
                    break;
                case "left":
                    if (Map.MovementValidation(Row, Col, direction))
                    {
                        Col -= 1;
                    }
                    break;
                case "right":
                    if (Map.MovementValidation(Row, Col, direction))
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
        public void ReduceHp()
        {
            HP--;
        }

    }
}
