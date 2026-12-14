using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.CursorVisible = false;

        var snake = new List<(int x, int y)> { (10, 10) }; // Тело змейки
        var dir = (x: 1, y: 0);                            // Направление (вправо)
        var food = (x: 15, y: 10);                         // Первое яблоко
        var rand = new Random();

        while (true)
        {
            // 1. Читаем стрелки
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.UpArrow: dir = (0, -1); break;
                    case ConsoleKey.DownArrow: dir = (0, 1); break;
                    case ConsoleKey.LeftArrow: dir = (-1, 0); break;
                    case ConsoleKey.RightArrow: dir = (1, 0); break;
                }
            }

            // 2. Двигаем голову (First() берёт самый первый элемент списка)
            var currentHead = snake.First();
            var head = (x: currentHead.x + dir.x, y: currentHead.y + dir.y);

            // 3. Проверка проигрыша
            if (head.x < 0 || head.y < 0 || head.x > 30 || head.y > 20 || snake.Contains(head))
                break;

            snake.Insert(0, head); // Ставим новую голову

            // 4. Еда или движение хвоста
            if (head.x == food.x && head.y == food.y)
            {
                food = (rand.Next(0, 30), rand.Next(0, 20)); // Новое яблоко
            }
            else
            {
                var tail = snake.Last(); // Берём последний элемент хвоста
                Console.SetCursorPosition(tail.x, tail.y);
                Console.Write(" ");
                snake.RemoveAt(snake.Count - 1);
            }

            // 5. Рисуем голову и еду
            Console.SetCursorPosition(head.x, head.y); Console.Write("O");
            Console.SetCursorPosition(food.x, food.y); Console.Write("@");

            Thread.Sleep(150);
        }

        Console.Clear();
        Console.WriteLine($"Игра окончена! Длина змейки: {snake.Count}");
    }
}
