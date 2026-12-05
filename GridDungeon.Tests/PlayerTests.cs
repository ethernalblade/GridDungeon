using Xunit;

namespace GridDungeon.Tests
{
    public class PlayerTests
    {
        [Fact]
        public void TakeDamage_MoreThanPlayerHealth_KillsPlayer()
        {
            Player player = new Player(0, 0);

            player.TakeDamage(100);

            Assert.Equal(0, player.HP);
            Assert.False(player.IsAlive);
        }
    }
}