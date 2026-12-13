using System;

class Board
{
    private readonly char[] cells = { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ' };

    public void Display()
    {
        for (int row = 0; row < 3; row++)
        {
            int start = row * 3;
            Console.WriteLine($" {CellLabel(start)} | {CellLabel(start + 1)} | {CellLabel(start + 2)}");
            if (row < 2)
                Console.WriteLine("---+---+---");
        }
        Console.WriteLine();
    }

    private string CellLabel(int index)
    {
        return cells[index] == ' ' ? (index + 1).ToString() : cells[index].ToString();
    }

    public bool Place(int position, char symbol)
    {
        if (position < 1 || position > 9 || cells[position - 1] != ' ')
            return false;
        cells[position - 1] = symbol;
        return true;
    }

    public bool HasWinner(char symbol)
    {
        int[,] lines = {
            {0, 1, 2}, {3, 4, 5}, {6, 7, 8},
            {0, 3, 6}, {1, 4, 7}, {2, 5, 8},
            {0, 4, 8}, {2, 4, 6}
        };
        for (int i = 0; i < lines.GetLength(0); i++)
        {
            if (cells[lines[i, 0]] == symbol &&
                cells[lines[i, 1]] == symbol &&
                cells[lines[i, 2]] == symbol)
                return true;
        }
        return false;
    }

    public bool IsFull()
    {
        foreach (char cell in cells)
            if (cell == ' ')
                return false;
        return true;
    }
}

class Player
{
    public string Name { get; }
    public char Symbol { get; }

    public Player(string name, char symbol)
    {
        Name = name;
        Symbol = symbol;
    }

    public int ChoosePosition()
    {
        while (true)
        {
            Console.Write($"{Name} ({Symbol}), choose a position (1-9): ");
            string? input = Console.ReadLine();
            if (input == null)
                return 0;
            if (int.TryParse(input, out int position) && position >= 1 && position <= 9)
                return position;
            Console.WriteLine("Invalid input. Enter a number from 1 to 9.");
        }
    }
}

class Game
{
    private readonly Board board = new Board();
    private readonly Player[] players = { new Player("Player 1", 'X'), new Player("Player 2", 'O') };
    private int currentPlayer = 0;

    public void Play()
    {
        Console.WriteLine("Welcome to Tic-Tac-Toe!");
        board.Display();
        while (true)
        {
            Player player = players[currentPlayer];
            int position = player.ChoosePosition();
            if (position == 0)
            {
                Console.WriteLine("Game ended.");
                break;
            }
            if (!board.Place(position, player.Symbol))
            {
                Console.WriteLine("This position is already occupied. Try again.");
                continue;
            }
            board.Display();
            if (board.HasWinner(player.Symbol))
            {
                Console.WriteLine($"{player.Name} ({player.Symbol}) wins!");
                break;
            }
            if (board.IsFull())
            {
                Console.WriteLine("It's a draw!");
                break;
            }
            currentPlayer = 1 - currentPlayer;
        }
    }
}

class Program
{
    static void Main()
    {
        new Game().Play();
    }
}
