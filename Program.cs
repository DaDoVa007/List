using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // 1. Створення списку прізвищ студентів
        List<string> students = new List<string>
        {
            "Андрущенко", "Іваненко", "Петренко", "Олійник", "Єрмоленко", "Коваленко"
        };

        Console.WriteLine("Початковий список студентів:");
        foreach (string name in students)
            Console.WriteLine(name);

        // 2. Виведення списку у зворотному порядку
        Console.WriteLine("\nСписок у зворотному порядку:");
        List<string> reversed = students.AsEnumerable().Reverse().ToList();
        foreach (string name in reversed)
            Console.WriteLine(name);

        // 3. Визначення кількості прізвищ, що починаються з голосної
        char[] vowels = { 'А', 'Е', 'Є', 'И', 'І', 'Ї', 'О', 'У', 'Ю', 'Я' };
        int count = 0;
        foreach (string name in students)
        {
            char firstLetter = Char.ToUpper(name[0]);
            if (vowels.Contains(firstLetter))
                count++;
        }
        Console.WriteLine($"\nКількість прізвищ, що починаються з голосної: {count}");

        // 4. Додавання нового прізвища у кінець та на початок
        students.Add("Мельник");       // кінець
        students.Insert(0, "Гнатюк");  // початок

        Console.WriteLine("\nСписок після додавання прізвищ:");
        foreach (string name in students)
            Console.WriteLine(name);

        Console.WriteLine("\nНатисніть будь-яку клавішу, щоб завершити...");
        Console.ReadKey();
    }
}
