using GridDungeon;

Player player;
bool running = true;
Console.CursorVisible = false;
string mapPath = Path.Combine(AppContext.BaseDirectory, "maps", "level1.txt");
Map first = new Map(mapPath);
int startRow = 20;
int startCol = 0;

player = new Player(startRow, startCol);
while (running)
{
    Console.SetCursorPosition(0, 0);
    Console.WriteLine($"Coins collected: {player.Coins}");
    Console.WriteLine($"Hp left: {player.HP}  ");
    first.Reveal(player.Row, player.Col);
    first.AreaDrawer(player.Row, player.Col);
    ConsoleKey key = Console.ReadKey(true).Key;
    switch (key)
    {
        case ConsoleKey.W:
        case ConsoleKey.UpArrow:
            player.Move(Direction.Up, first);
            break;
        case ConsoleKey.S:
        case ConsoleKey.DownArrow:
            player.Move(Direction.Down, first);
            break;
        case ConsoleKey.A:
        case ConsoleKey.LeftArrow:
            player.Move(Direction.Left, first);
            break;
        case ConsoleKey.D:
        case ConsoleKey.RightArrow:
            player.Move(Direction.Right, first);
            break;
        case ConsoleKey.Escape:
            running = false;
            break;

    }
    char interaction = first.StepOn(player.Row, player.Col);
    bool won = interaction == 'd';
    if (interaction == 'm')
    {
        player.AddCoin();
        if (first.OpenDoor(player.Coins))
        {
            Console.WriteLine("The door is open!");
        }
    }
    else if(interaction == 't')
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
        first = new Map(mapPath);
        player = new Player(startRow, startCol);
        if (running)
        {
            Console.Clear();    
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