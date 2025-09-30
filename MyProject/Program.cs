using System;

class Program
{
    static bool CanPlace(int n, int a, int b, int h, int w, int d)
    {
        int width1 = (a + 2 * d);
        int height1 = (b + 2 * d);
        int width2 = (b + 2 * d);
        int height2 = (a + 2 * d);

        int count1 = (h / height1) * (w / width1);
        int count2 = (h / height2) * (w / width2);

        return count1 >= n || count2 >= n;
    }

    static void Main()
    {
        Console.Write("Введите количество электронных модулей: ");
        int n = int.Parse(Console.ReadLine());
        Console.Write("Введите размеры модуля (ширина высота): ");
        string[] sizes = Console.ReadLine().Split();
        int a = int.Parse(sizes[0]);
        int b = int.Parse(sizes[1]);
        Console.Write("Введите размеры платы (ширина высота): ");
        sizes = Console.ReadLine().Split();
        int w = int.Parse(sizes[0]);
        int h = int.Parse(sizes[1]);

        int maxD = 0;
        int d = 0;

        while (true)
        {
            if (CanPlace(n, a, b, h, w, d))
            {
                maxD = d;
                d++;
            }
            else
            {
                break;
            }
        }

        Console.WriteLine($"Максимальная толщина защитного слоя: {maxD} мм");
    }
}