using Xunit;

namespace GridDungeon.Tests
{
    public class MapTests
    {
        [Fact]
        public void Map_ReadFromFile_CorrectlyInitializesStartPosition()
        {
            Map map = LoadMapFromText(".M.\n.#D\nS..");

            Assert.Equal(2, map.StartRow);
            Assert.Equal(0, map.StartCol);
        }
        [Theory]
        [InlineData("XM.\n.#D\nS..", "Unknown character")]
        [InlineData(".M.\n.#D\n...", "start position")]
        [InlineData(".M.\n.#D\nSS.", "start position")]
        [InlineData("...\n.#D\nS..", "coin")]
        [InlineData(".M.\n.#.\nS..", "door")]
        [InlineData(".M..\n.#D\nS..", "Inconsistent")]
        [InlineData("", "empty")]
        public void Map_InvalidMap_ThrowsInvalidDataException(string mapText, string expectedMessagePart)
        {
            var ex = Assert.Throws<InvalidDataException>(() => LoadMapFromText(mapText));
            Assert.Contains(expectedMessagePart, ex.Message);
        }
        [Fact]
        public void Map_FileNotFound_ThrowsFileNotFoundException()
        {
            string mapPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid()+".txt");
            var ex = Assert.Throws<FileNotFoundException>(() => new Map(mapPath));
            Assert.Contains("not found", ex.Message);
        }
        [Fact]
        public void Map_StepOnCoin_CollectCoinOnlyOnce()
        {
            Map map = LoadMapFromText("SMD\n.#.\n...");

            StepResult first = map.StepOn(0, 1);
            StepResult second = map.StepOn(0, 1);

            Assert.Equal(StepResult.CoinCollected, first);
            Assert.Equal(StepResult.None, second);
        }
        [Fact]
        public void Map_StepOnTrap_TriggerTrapOnlyOnce()
        {
            Map map = LoadMapFromText("STD\n.#.\n.M.");

            StepResult first = map.StepOn(0, 1);
            StepResult second = map.StepOn(0, 1);

            Assert.Equal(StepResult.TrapTriggered, first);
            Assert.Equal(StepResult.None, second);
        }
        [Fact]
        public void Map_Door_BlocksUntilOpened()
        {
            Map map = LoadMapFromText("MSD\n.#.\n...");
            Player player = new Player(map.StartRow, map.StartCol);
            player.Move(Direction.Right, map);

            Assert.Equal(map.StartRow, player.Row);
            Assert.Equal(map.StartCol, player.Col);

            bool doorOpened = map.OpenDoor(1);

            Assert.True(doorOpened);

            player.Move(Direction.Right, map);

            Assert.Equal(0, player.Row);
            Assert.Equal(2, player.Col);

        }
        [Fact]
        public void Map_OpenDoor_StaysClosedWhenCoinsMissing()
        {
            Map map = LoadMapFromText("MSD\nM#.\n...");
            Player player = new Player(map.StartRow, map.StartCol);

            bool doorOpened = map.OpenDoor(1);
            player.Move(Direction.Right, map);

            Assert.False(doorOpened);
            Assert.Equal(map.StartRow, player.Row);
            Assert.Equal(map.StartCol, player.Col);
        }
        [Theory]
        [InlineData(Direction.Up)]
        [InlineData(Direction.Down)]
        [InlineData(Direction.Left)]
        [InlineData(Direction.Right)]
        public void Map_MoveToWallOrEdge_PlayerStaysInPlace(Direction direction)
        {
            Map map = LoadMapFromText("S#D\n#M.\n...");
            Player player = new Player(map.StartRow, map.StartCol);

            player.Move(direction, map);

            Assert.Equal(map.StartRow, player.Row);
            Assert.Equal(map.StartCol, player.Col);
        }

        private static Map LoadMapFromText(string mapText)
        {
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, mapText);
                return new Map(path);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}