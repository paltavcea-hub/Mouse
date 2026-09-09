using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();

            // Находим кавычки
            int firstQuote = input.IndexOf('"');
            int secondQuote = input.IndexOf('"', firstQuote + 1);

            // Извлекаем владельца
            string owner = input.Substring(firstQuote + 1, secondQuote - firstQuote - 1);

            // Извлекаем оставшуюся часть
            string rest = input.Substring(secondQuote + 1).Trim();
            string[] parts = rest.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            string date = parts[0];
            int cost = int.Parse(parts[1]);

            
            Console.WriteLine("Владелец: " + owner);
            Console.WriteLine("Дата: " + date);
            Console.WriteLine("Стоимость: " + cost);
        }
    }
}
