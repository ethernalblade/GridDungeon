using System.Numerics;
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
        [InlineData("XM.\n.#D\nS..")]
        [InlineData(".M.\n.#D\n...")]
        [InlineData(".M.\n.#D\nSS.")]
        [InlineData("...\n.#D\nS..")]
        [InlineData(".M.\n.#.\nS..")]
        [InlineData(".M..\n.#D\nS..")]
        [InlineData("")]
        public void Map_InvalidMap_ThrowsInvalidDataException(string mapText)
        {
            Assert.Throws<InvalidDataException>(() => LoadMapFromText(mapText));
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