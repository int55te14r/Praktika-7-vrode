using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Praktika_7_vrode
{
    internal class Program
    {
        ////Задание 1
        //static void Swap(ref int a, ref int b)
        //{
        //    int c = a;
        //    a = b;
        //    b = c;
        //}

        //static void Divide(int divided, int divisor, out int quotient, out int remainder)
        //{
        //    quotient = divided / divisor;
        //    remainder = divided % divisor;

        //    Console.WriteLine($"частное = {quotient} остаток = {remainder}");
        //}

        //static void Main(string[] args)
        //{
        //    Console.WriteLine("Введите первое число:");
        //    int a = Convert.ToInt32(Console.ReadLine());
        //    Console.WriteLine("Введите второе число:");
        //    int b = Convert.ToInt32(Console.ReadLine());

        //    Console.WriteLine($"первое число: {a}");
        //    Console.WriteLine($"второе число : {b}");

        //    Swap(ref a, ref b);
        //    Console.WriteLine($"измененные значения после обмена:");
        //    Console.WriteLine($"превое число:{a}");
        //    Console.WriteLine($"второе число:{b}");

        //    Console.WriteLine($"Введите делимое:");
        //    int divided = Convert.ToInt32(Console.ReadLine());
        //    Console.WriteLine($"Введите делитель:");
        //    int divisor = Convert.ToInt32(Console.ReadLine());

        //    Divide(divided, divisor, out int quotient, out int remainder);
        //}

        //Задание 2

        //static void FindMinMax(out int min, out int max, params int[] numbers)
        //{
        //    if (numbers == null || numbers.Length == 0)
        //    {
        //        min = int.MinValue;
        //        max = int.MaxValue;
        //        Console.WriteLine("Ошибка массив пустой");
        //        return;
        //    }

        //    min = numbers[0];
        //    max = numbers[0];

        //    foreach (int n in numbers)
        //    {
        //        if (n < min) min = n;
        //        if (n > max) max = n;
        //    }
        //}

        //static void Main(string[] args)
        //{
        //    Console.WriteLine("Введите числа через пробел:");
        //    string input = Console.ReadLine();

        //    int[] numbers = Array.ConvertAll(input.Split(' '), int.Parse);

        //    FindMinMax(out int min, out int max, numbers);

        //    Console.WriteLine($"Минимум: {min} Максимум : {max}");
        //}

        //Заданеи 3

        static void Fillrandom(int[] array, int min, int max)
        {
            Random rand = new Random();
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = rand.Next(min, max + 1);
            }
        }

        static int CountEven(int[] array, int index = 0)
        {
            if (index == array.Length) return 0;   
            int count = (array[index] % 2 == 0) ? 1 : 0;
            return count + CountEven(array, index + 1);
        }

        static void PrintArray(params int[] array)
        {
            Console.WriteLine(string.Join (",",  array));
        }
        static void Main(string[] args)
        {
            int[] numbers = new int[10];

            Fillrandom(numbers, 1, 100);

            Console.WriteLine("Сгенерированный массив:");
            PrintArray(numbers);

            int evenCount = CountEven(numbers);
            Console.WriteLine("Количество четных:"+ evenCount);

            Console.WriteLine("Введите дополнительные числа через пробел:");
            string input = Console.ReadLine();

            string[] parts = input.Split(' ');
            int oldLength = numbers.Length;

            Array.Resize(ref numbers, numbers.Length + parts.Length);

            for (int i = 0; i < parts.Length; i++)
            {
                numbers[oldLength+ i] = int.Parse(parts[i]);
            }
            Console.WriteLine("Массив после добавления:");
            PrintArray(numbers);

            evenCount = CountEven(numbers);
            Console.WriteLine("Количество четных:" + evenCount);
        }
    }
}
