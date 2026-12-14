using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Test1
{
    class Programm
    {
        static void Main()
        {

            Console.WriteLine("Как тебя зовут?");

            string Name = Console.ReadLine(); // записать ввод пользователя

            Console.WriteLine("привет" + Name);
        

            Console.WriteLine("Как твое настроение");

            string human = Console.ReadLine(); // записать ввод пользователя 

            Console.WriteLine("отлично, хорошего дня");

            Console.WriteLine("Сегодня у нас 30.11.2026");

            // Время 
            
            Console.WriteLine("Время");

            string dtime = Console.ReadLine(); // записвть ввод пользователя 

            Console.Write($"\rвремя: {DateTime.Now:HH:mm:ss}");

            Thread.Sleep(1000);

            // Калькулятор 

            Console.WriteLine("Могу посчитать любое число твое число");

            string chislo = Console.ReadLine(); // любое число пользователя

            var otvet = new DataTable().Compute(chislo, null);

            Console.WriteLine($"Ответ: {otvet}");






        }




























    }
}

