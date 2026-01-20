using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR_12
{
    internal class Program
    {
        public static string Shifr(string input)
        {
            char[] chars = input.ToCharArray();

            for (int i = 0; i + 1 < chars.Length; i += 2)
            {
                char temp = chars[i]; // Заполняем ячейку памяти
                chars[i] = chars[i + 1]; // настояща ячейка = следующая ячейка (потому что + 1)
                chars[i + 1] = temp; // присваиваем следующей ячейке заполненную выше ячейку памяти
            }
            return new string(chars); // возвращаем массив в виде строки
        }
        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("Введите слово: ");
            string slovo = Console.ReadLine();
            slovo = Shifr(slovo);
            Console.WriteLine($"Шифр: {slovo}");
            Console.ReadLine();
        }
    }
}
