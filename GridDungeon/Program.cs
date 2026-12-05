using GridDungeon;
bool running = true;
Console.CursorVisible = false;
int level = 1;
while (running)
{
    Console.Clear();
    Map? currentMap = LoadMap(GetMapPath(level));
    if (currentMap == null)
    {
        Console.CursorVisible = true;
        return;
    }
    Player player = new Player(currentMap.StartRow, currentMap.StartCol);
    bool won;
    do
    {
        DrawScreen(player, currentMap);
        bool keepPlaying = HandleInput(player, currentMap);
        if (!keepPlaying)
        {
            return;
        }
        won = ApplyStep(currentMap, player);
    } while (!won && player.IsAlive);

    if (won && File.Exists(GetMapPath(level + 1)))
    {
        level++;                       
    }
    else
    {
        running = ShowResult(won);     
        if (running && won)
        {
            level = 1;                 
        }
    }
}




static string GetMapPath(int level)
{
    return Path.Combine(AppContext.BaseDirectory, "maps", $"level{level}.txt");
}

static bool AskPlayAgain()
{
    bool playAgain = false;
    do
    {
        Console.WriteLine("Wanna play again? (Y or N)");
        switch (Console.ReadLine()?.ToLower())
        {
            case "y":
                playAgain = true;
                break;
            case "n":
                Console.WriteLine("Exiting the game...");
                return playAgain;
            default:
                Console.WriteLine("Invalid input. Please enter Y or N.");
                break;

        }

    } while (playAgain == false);
    return playAgain;
}

static Map? LoadMap(string mapPath)
{
    try
    {
        return new Map(mapPath);
    }
    catch (FileNotFoundException ex)
    {
        Console.WriteLine(ex.Message);
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
        return null;
    }
    catch (InvalidDataException ex)
    {

        Console.WriteLine($"Invalid data: {ex.Message}");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
        return null;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An unexpected error occurred: {ex.Message}");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
        return null;
    }

}

static void DrawScreen(Player player, Map currentMap)
{
    Console.SetCursorPosition(0, 0);
    Console.WriteLine($"Coins collected: {player.Coins}");
    Console.WriteLine($"Hp left: {player.HP}  ");
    currentMap.Reveal(player.Row, player.Col);
    currentMap.AreaDrawer(player.Row, player.Col);
}
static bool HandleInput(Player player, Map currentMap)
{
    ConsoleKey key = Console.ReadKey(true).Key;
    switch (key)
    {
        case ConsoleKey.W:
        case ConsoleKey.UpArrow:
            player.Move(Direction.Up, currentMap);
            break;
        case ConsoleKey.S:
        case ConsoleKey.DownArrow:
            player.Move(Direction.Down, currentMap);
            break;
        case ConsoleKey.A:
        case ConsoleKey.LeftArrow:
            player.Move(Direction.Left, currentMap);
            break;
        case ConsoleKey.D:
        case ConsoleKey.RightArrow:
            player.Move(Direction.Right, currentMap);
            break;
        case ConsoleKey.Escape:
            Console.CursorVisible = true;
            return false;

    }
    return true;
}
static bool ApplyStep(Map currentMap, Player player)
{
    StepResult interaction = currentMap.StepOn(player.Row, player.Col);
    bool won = interaction == StepResult.ExitReached;
    if (interaction == StepResult.CoinCollected)
    {
        player.AddCoin();
        if (currentMap.OpenDoor(player.Coins))
        {
            Console.WriteLine("The door is open!");
        }
    }
    else if (interaction == StepResult.TrapTriggered)
    {
        player.TakeDamage(1);
    }
    return won;
}

static bool ShowResult(bool won)
{

    Console.WriteLine(won ? "You win!                 " : "You died!                  ");
    Console.CursorVisible = true;
    bool playAgain = AskPlayAgain();
    if (playAgain)
    {
        Console.CursorVisible = false;
    }
    return playAgain;

}