using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        var lst = new DbList();
        string file = "data.json";

        while (true)
        {
            Console.WriteLine("\n1.Додати на початок  2.Видалити з середини  3.Друк  4.Мін/Макс Оцінка  5.Пошук  6.Зберегти  7.Завантажити  0.Вихід");
            Console.Write("Вибір: ");

            string c = Console.ReadLine();

            try
            {
                switch (c)
                {
                    case "1":
                        Console.Write("Предмет (0-Math, 1-Physics, 2-History, 3-computer science): ");
                        Subject sub = (Subject)int.Parse(Console.ReadLine());

                        Console.Write("Оцінка: ");
                        double grd = double.Parse(Console.ReadLine());

                        Console.Write("Здано (true/false): ");
                        bool pass = bool.Parse(Console.ReadLine());

                        lst.AddFirst(new Data { Sub = sub, Grd = grd, Pass = pass });
                        lst.Print();
                        break;

                    case "2":
                        lst.RmMid();
                        lst.Print();
                        break;

                    case "3":
                        lst.Print();
                        break;

                    case "4":
                        lst.MinMax(out double min, out double max);
                        Console.WriteLine($"\nМін оцінка: {min}");
                        Console.WriteLine($"Макс оцінка: {max}");
                        break;

                    case "5":
                        lst.Search();
                        break;

                    case "6":
                        lst.Save(file);
                        Console.WriteLine("Збережено!");
                        break;

                    case "7":
                        lst.Load(file);
                        lst.Print();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Невірний ввід!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ПОМИЛКА: {ex.Message}");
            }
        }
    }
}