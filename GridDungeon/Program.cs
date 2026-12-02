using GridDungeon;

Player player;
bool running = true;
Console.CursorVisible = false;
string mapPath = Path.Combine(AppContext.BaseDirectory, "maps", "level1.txt");
Map? currentMap = LoadMap(mapPath);
if (currentMap == null)
{
    return;                                
}

player = new Player(currentMap.StartRow, currentMap.StartCol);
while (running)
{
    Console.SetCursorPosition(0, 0);
    Console.WriteLine($"Coins collected: {player.Coins}");
    Console.WriteLine($"Hp left: {player.HP}  ");
    currentMap.Reveal(player.Row, player.Col);
    currentMap.AreaDrawer(player.Row, player.Col);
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
            running = false;
            break;

    }
    Tile interaction = currentMap.StepOn(player.Row, player.Col);
    bool won = interaction == Tile.Door;
    if (interaction == Tile.Coin)
    {
        player.AddCoin();
        if (currentMap.OpenDoor(player.Coins))
        {
            Console.WriteLine("The door is open!");
        }
    }
    else if(interaction == Tile.TriggeredTrap)
    {
        player.TakeDamage(1);
    }

    if (won || !player.IsAlive)
    {
        string message = won ? "You win!                 " : "You died!                  "; 
        Console.WriteLine(message);
        Console.CursorVisible = true;
        running = AskPlayAgain();
        Console.CursorVisible = false;
        if (running)
        {
            Console.Clear();
            currentMap = LoadMap(mapPath);
            if (currentMap == null)
            {
                return;
            }
            player = new Player(currentMap.StartRow, currentMap.StartCol);
        }
    }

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
        Console.WriteLine($"File not found: {ex.Message}");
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
