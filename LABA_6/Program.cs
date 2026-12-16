using System;
using System.Collections.Generic;

namespace LABA_6
{
    /// <summary>
    /// Представляет действие, выполняемое при выборе пункта меню.
    /// </summary>
    public delegate void MenuAction();

    /// <summary>
    /// Главный класс программы.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Организует работу главного меню лабораторной работы.
        /// </summary>
        static void Main()
        {
            ScreenUtils.Initialize();

            InputValidator validator = new InputValidator();
            Utils utils = new Utils();

            Dictionary<int, MenuAction> menu = new Dictionary<int, MenuAction>();

            menu.Add(1, TaskRunner.RunCalculator);
            menu.Add(2, TaskRunner.RunExtensions);
            menu.Add(3, TaskRunner.RunAnonymousTypes);
            menu.Add(4, TaskRunner.RunCats);
            menu.Add(5, TaskRunner.RunFractions);

            int choice = 0;

            do
            {
                Console.Clear();
                ScreenUtils.DrawPicture("laba");
                ScreenUtils.PaintHeader("\n\tЛАБОРАТОРНАЯ РАБОТА 6");

                Console.WriteLine("\n\t1) Калькулятор");
                Console.WriteLine("\t2) Расширяющие методы");
                Console.WriteLine("\t3) Анонимные типы");
                Console.WriteLine("\t4) Кот");
                Console.WriteLine("\t5) Дроби");
                Console.WriteLine("\n\t-1) Выход из программы");

                ScreenUtils.Paint("\n\tВыберите действие >> ", Color.Cyan);

                choice = validator.GetInt();

                if (choice == -1)
                {
                    break;
                }

                if (!menu.ContainsKey(choice))
                {
                    ScreenUtils.PrintError("\n\tТакого пункта меню нет :(");
                    utils.WaitForContinue();
                    continue;
                }

                Console.Clear();
                menu[choice]();

                utils.WaitForContinue();

            } while (true);
        }
    }
}