using System;
using System.IO;
using Tyuiu.BolohovcevaSV.Sprint5.Task1.V8.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint5.Task1.V8
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт 5 | Выполнила: Болоховцева С. В. | СМАРТб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт 5                                                                *");
            Console.WriteLine("* Тема: Класс File. Запись набора данных в текстовый файл                 *");
            Console.WriteLine("* Задание №1                                                              *");
            Console.WriteLine("* Вариант №8                                                              *");
            Console.WriteLine("* Выполнила: Болоховцева София Вячеславовна | СМАРТб-26-1                 *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Табулировать функцию F(x) на диапазоне [-5; 5] с шагом 1.               *");
            Console.WriteLine("* При делении на ноль вернуть значение 0.                                 *");
            Console.WriteLine("* Результат сохранить в текстовый файл.                                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("* Начальное значение: -5                                                 *");
            Console.WriteLine("* Конечное значение: 5                                                    *");
            Console.WriteLine("* Шаг: 1                                                                  *");
            Console.WriteLine("***************************************************************************");

            string path = ds.SaveToFileTextData(-5, 5);

            string[] lines = File.ReadAllLines(path);

            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("*       X       |       F(X)                                              *");
            Console.WriteLine("***************************************************************************");

            for (int i = 0; i < lines.Length; i++)
            {
                double y = Convert.ToDouble(lines[i]);

                Console.WriteLine("* {0,10} | {1,10:F2}                                             *", i - 5, y);
            }

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Файл сохранен:                                                          *");
            Console.WriteLine(path);
            Console.WriteLine("***************************************************************************");

            Console.ReadLine();
        }
    }
}



