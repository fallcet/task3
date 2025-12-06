using System;

class Program
{
    static void Main(string[] args)
    {
        
        Console.Write("Введіть число: ");
        string input = Console.ReadLine();

        
        double number;

       
        if (!double.TryParse(input, out number))
        {
            Console.WriteLine("Помилка: введено не числове значення!");
            return;
        }

        
        if (number > 0)
        {
            Console.WriteLine($"Число {number} є додатним.");
        }
        else if (number < 0)
        {
            Console.WriteLine($"Число {number} є від'ємним.");
        }
        else
        {
            Console.WriteLine("Число є нулем.");
        }
    }
}
