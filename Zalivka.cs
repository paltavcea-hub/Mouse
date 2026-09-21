using System;
using System.IO;

namespace Zashita
{
    class Program
    {
        static void Main()
        {
            string filename = @"C:\Users\Мышь\source\repos\Zashita\zashita.txt";

            string[] lines = File.ReadAllLines(filename);

            Console.WriteLine("Исходная сетка:\n");
            PrintGrid(lines);

            Console.Write("Введите координату X (строка, от 0): ");
            int x = int.Parse(Console.ReadLine());

            Console.Write("Введите координату Y (столбец, от 0): ");
            int y = int.Parse(Console.ReadLine());

            if (x < 0 || x >= lines.Length || y < 0 || y >= lines[x].Length)
            {
                Console.WriteLine("Координаты вне диапазона!");
                return;
            }

            char targetChar = lines[x][y];
            Console.WriteLine($"\nВ координатах [{x},{y}] находится: '{targetChar}'");

            Console.Write("Введите символ для замены: ");
            char newChar = Console.ReadLine()[0];

            if (targetChar == newChar)
            {
                Console.WriteLine("Символы совпадают, заменять нечего!");
                return;
            }

            FloodFill(lines, x, y, targetChar, newChar);

            Console.WriteLine("\nРезультат после замены:");
            PrintGrid(lines);

            File.WriteAllLines(filename, lines);
            Console.WriteLine($"\nРезультат сохранён в {filename}");
        }

        static void FloodFill(string[] lines, int x, int y, char oldChar, char newChar)
        {
            if (x < 0 || x >= lines.Length) return;
            if (y < 0 || y >= lines[x].Length) return;

            if (lines[x][y] != oldChar) return;

            lines[x] = lines[x].Substring(0, y) + newChar + lines[x].Substring(y + 1);

            FloodFill(lines, x - 1, y, oldChar, newChar); 
            FloodFill(lines, x + 1, y, oldChar, newChar);
            FloodFill(lines, x, y - 1, oldChar, newChar); 
            FloodFill(lines, x, y + 1, oldChar, newChar); 
        }

        static void PrintGrid(string[] lines)
        {
            for (int i = 0; i < lines.Length; i++)
            {
                Console.Write($"Строка {i}: ");
                Console.WriteLine(lines[i]);
            }
        }
    }
}