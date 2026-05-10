using System;
using System.Text;

class Program
{
    static char[,] board = new char[3, 3];
    static char currentPlayer = 'X';

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        while (true)
        {
            StartGame();

            Console.WriteLine();
            Console.Write("Сыграть ещё раз? да/нет: ");
            string answer = Console.ReadLine()?.ToLower();

            if (answer != "да" && answer != "нет")
            {
                break;
            }
        }
    }

    static void StartGame()
    {
        InitBoard();
        currentPlayer = 'X';

        while (true)
        {
            // можно вставить после этой строки "Console.Clear();" что бы очищался терминал и выглядело более окуратно но не будет видна последовательность ходов
            DrawBoard();

            Console.WriteLine($"Ход игрока: {currentPlayer}");

            int move = ReadMove();
            int row = (move - 1) / 3;
            int col = (move - 1) % 3;

            board[row, col] = currentPlayer;

            if (CheckWin(currentPlayer))
            {
                Console.Clear();
                DrawBoard();
                Console.WriteLine($"Победил игрок {currentPlayer}!");
                break;
            }

            if (CheckDraw())
            {
                Console.Clear();
                DrawBoard();
                Console.WriteLine("Ничья!");
                break;
            }

            SwitchPlayer();
        }
    }

    static void InitBoard()
    {
        char number = '1';

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                board[i, j] = number++;
            }
        }
    }

    static void DrawBoard()
    {
        Console.WriteLine("Крестики-нолики");
        Console.WriteLine();

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($" {board[i, 0]} | {board[i, 1]} | {board[i, 2]} ");

            if (i < 2)
            {
                Console.WriteLine("---+---+---");
            }
        }

        Console.WriteLine();
    }

    static int ReadMove()
    {
        while (true)
        {
            Console.Write("Введите номер клетки от 1 до 9: ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int move))
            {
                Console.WriteLine("Ошибка: нужно ввести число.");
                continue;
            }

            if (move < 1 || move > 9)
            {
                Console.WriteLine("Ошибка: число должно быть от 1 до 9.");
                continue;
            }

            int row = (move - 1) / 3;
            int col = (move - 1) % 3;

            if (board[row, col] == 'X' || board[row, col] == 'O')
            {
                Console.WriteLine("Ошибка: эта клетка уже занята.");
                continue;
            }

            return move;
        }
    }

    static void SwitchPlayer()
    {
        currentPlayer = currentPlayer == 'X' ? 'O' : 'X';
    }

    static bool CheckWin(char player)
    {
        // Проверка строк
        for (int i = 0; i < 3; i++)
        {
            if (board[i, 0] == player &&
                board[i, 1] == player &&
                board[i, 2] == player)
            {
                return true;
            }
        }

        // Проверка столбцов
        for (int i = 0; i < 3; i++)
        {
            if (board[0, i] == player &&
                board[1, i] == player &&
                board[2, i] == player)
            {
                return true;
            }
        }

        // Проверка диагоналей
        if (board[0, 0] == player &&
            board[1, 1] == player &&
            board[2, 2] == player)
        {
            return true;
        }

        if (board[0, 2] == player &&
            board[1, 1] == player &&
            board[2, 0] == player)
        {
            return true;
        }

        return false;
    }

    static bool CheckDraw()
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (board[i, j] != 'X' && board[i, j] != 'O')
                {
                    return false;
                }
            }
        }

        return true;
    }
}