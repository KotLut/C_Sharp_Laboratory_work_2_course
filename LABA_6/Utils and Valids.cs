using System;
using System.Text;

namespace LABA_6
{
    /// <summary>
    /// Содержит цветовые коды для оформления текста
    /// и фона консольного приложения.
    /// </summary>
    public static class Color
    {
        public const string Reset = "\u001b[0m";
        public const string Red = "\u001b[31m";
        public const string Green = "\u001b[32m";
        public const string Yellow = "\u001b[33m";
        public const string Blue = "\u001b[34m";
        public const string Purple = "\u001b[35m";
        public const string Cyan = "\u001b[36m";
        public const string White = "\u001b[37m";
        public const string Brown = "\u001b[38;5;94m";
        public const string Gray = "\u001b[90m";
        public const string Pink = "\u001b[38;5;162m";

        public const string TotalRed = "\u001b[0;30;41m";
        public const string TotalGreen = "\u001b[0;30;42m";
        public const string TotalYellow = "\u001b[0;30;43m";
        public const string TotalBlue = "\u001b[0;30;44m";
        public const string TotalPurple = "\u001b[0;30;45m";
        public const string TotalCyan = "\u001b[0;30;46m";
        public const string TotalWhite = "\u001b[0;30;47m";
    }

    /// <summary>
    /// Содержит методы оформления консольного интерфейса
    /// и вывода графических элементов.
    /// </summary>
    public static class ScreenUtils
    {
        private static int _lastCat = 0;

        /// <summary>
        /// Устанавливает кодировку UTF-8 для вывода в консоль.
        /// </summary>
        public static void Initialize()
        {
            Console.OutputEncoding = Encoding.UTF8;
        }

        /// <summary>
        /// Выводит цветной текст без перехода на новую строку.
        /// </summary>
        /// <param name="text">Выводимый текст.</param>
        /// <param name="color">Цвет текста или фона.</param>
        public static void Paint(string text, string color)
        {
            Console.Write(color + text + Color.Reset);
        }

        /// <summary>
        /// Выводит цветной текст с переходом на новую строку.
        /// </summary>
        /// <param name="text">Выводимый текст.</param>
        /// <param name="color">Цвет текста или фона.</param>
        public static void PaintLine(string text, string color)
        {
            Console.WriteLine(color + text + Color.Reset);
        }

        /// <summary>
        /// Выводит заголовок раздела программы.
        /// </summary>
        /// <param name="text">Текст заголовка.</param>
        public static void PaintHeader(string text)
        {
            PaintLine(text, Color.Cyan);
        }

        /// <summary>
        /// Выводит сообщение об ошибке красным цветом.
        /// </summary>
        /// <param name="message">Текст сообщения об ошибке.</param>
        public static void PrintError(string message)
        {
            PaintLine(message, Color.Red);
        }

        /// <summary>
        /// Выводит случайное изображение кота указанным цветом.
        /// Исключает повторение предыдущего изображения.
        /// </summary>
        /// <param name="color">Цвет изображения.</param>
        /// <param name="random">Генератор случайных чисел.</param>
        public static void DrawCat(string color, Random random)
        {
            int number = 0;
            string picture = "";

            do
            {
                number = random.Next(1, 6);
            } while (number == _lastCat);

            _lastCat = number;

            switch (number)
            {
                case 1:
                    picture = """

                           |\__/,|   (`\
                           |o o  |__ _)
                         _.( T   )  `  /
                        ((_ `^--' /_<  \
                        `` `-'(((/  (((/

                """;
                    break;

                case 2:
                    picture = """

                           |\---/|
                           | ,_, |
                            \_`_/-..----.
                         ___/ `   ' ,""+ \
                        (__...'   __\    |`.___.';
                          (_,...'(_,.`__)/'.....+

                """;
                    break;

                case 3:
                    picture = """

                         .       .
                         |\_---_/|
                        /   o_o   \
                        |    U    |
                        \  ._I_.  /
                         `-_____-'

                """;
                    break;

                case 4:
                    picture = """

                            /\_____/\
                           /  o   o  \
                          ( ==  ^  == )
                           )         (
                          (           )
                         ( (  )   (  ) )
                        (__(__)___(__)__)

                """;
                    break;

                case 5:
                    picture = """

                          ,_     _,
                          |\\___//|
                          |=6   6=|
                          \=._Y_.=/
                           )  `  (    ,
                          /       \  ((
                          |       |   ))
                         /| |   | |\_//
                         \| |._.| |/-`
                          '"'   '"'

                """;
                    break;

                default:
                    PrintError("\tКотик убежал :(");
                    return;
            }

            PaintLine(picture, color);
        }

        /// <summary>
        /// Выводит ASCII-изображение по указанному названию.
        /// </summary>
        /// <param name="name">Название изображения.</param>
        public static void DrawPicture(string name)
        {
            string color = "";
            string picture = "";

            switch (name)
            {
                case "laba":
                    color = Color.TotalCyan;
                    picture = """

                     /\_/\  /\_/\  /\_/\  /\_/\  /\_/\  /\_/\  /\_/\  /\_/\ 
                    ( o.o )( o.o )( o.o )( o.o )( o.o )( o.o )( o.o )( o.o )
                     > ^ <  > ^ <  > ^ <  > ^ <  > ^ <  > ^ <  > ^ <  > ^ < 
                     /\_/\       __   ___   ___  ___     ____         /\_/\ 
                    ( o.o )     / /  / _ | / _ )/ _ |   / __/        ( o.o )
                     > ^ <     / /__/ __ |/ _  / __ |  / _ \          > ^ < 
                     /\_/\    /____/_/ |_/____/_/ |_|__\___/          /\_/\ 
                    ( o.o )                        /___/             ( o.o )
                     > ^ <                                            > ^ < 
                     /\_/\  /\_/\  /\_/\  /\_/\  /\_/\  /\_/\  /\_/\  /\_/\ 
                    ( o.o )( o.o )( o.o )( o.o )( o.o )( o.o )( o.o )( o.o )
                     > ^ <  > ^ <  > ^ <  > ^ <  > ^ <  > ^ <  > ^ <  > ^ < 

                    """;

                    break;

                case "goodbye":
                    color = Color.Green;
                    picture = """

                        ···························································································
                        :                                                                                         :
                        :      .::::       .::::         .::::     .:::::    .:: .::   .::      .::.::::::::.::   :
                        :    .:    .::   .::    .::    .::    .::  .::   .:: .:    .::  .::    .:: .::      .::   :
                        :   .::        .::        .::.::        .::.::    .::.:     .::  .:: .::   .::      .::   :
                        :   .::        .::        .::.::        .::.::    .::.::: .:       .::     .::::::  .:    :
                        :   .::   .::::.::        .::.::        .::.::    .::.:     .::    .::     .::      .:    :
                        :    .::    .:   .::     .::   .::     .:: .::   .:: .:      .:    .::     .::            :
                        :     .:::::       .::::         .::::     .:::::    .:::: .::     .::     .::::::::.::   :
                        :                                                                                         :
                        ···························································································

                    """;

                    break;

                default:
                    PrintError("\tКартинки нет :(");
                    return;
            }

            PaintLine(picture, color);
        }
    }

    /// <summary>
    /// Содержит вспомогательные методы управления программой.
    /// </summary>
    public class Utils
    {

        /// <summary>
        /// Приостанавливает выполнение программы до ввода
        /// пользователем строки.
        /// </summary>
        public void WaitForContinue()
        {
            ScreenUtils.Paint("\n\tВведите что-нибудь для продолжения >> ", Color.Gray);
            Console.ReadLine();
        }
    }


    /// <summary>
    /// Организует ввод данных с клавиатуры и проверку
    /// корректности введённых значений.
    /// </summary>
    public class InputValidator
    {

        /// <summary>
        /// Организует ввод целого числа с проверкой корректности.
        /// </summary>
        /// <returns>Введённое целое число.</returns>
        public int GetInt()
        {
            string input = "";
            while (true)
            {
                input = Console.ReadLine();

                try
                {
                    return Convert.ToInt32(input);
                }
                catch (FormatException)
                {
                    ScreenUtils.PrintError("\tНекорректный ввод :(");
                    ScreenUtils.Paint("\tПовторите ввод >> ", Color.Yellow);
                }
                catch (OverflowException)
                {
                    ScreenUtils.PrintError("\tСлишком большое число :(");
                    ScreenUtils.Paint("\tПовторите ввод >> ", Color.Yellow);
                }
            }
        }

        /// <summary>
        /// Организует ввод целого числа с проверкой корректности.
        /// </summary>
        /// <returns>Введённое целое число.</returns>
        public int GetInt(int min, int max)
        {
            int result = GetInt();

            while (result < min || result > max)
            {
                ScreenUtils.PrintError($"\tЧисло должно быть от {min} до {max} :(");
                ScreenUtils.Paint("\tПовторите ввод >> ", Color.Yellow);

                result = GetInt();
            }

            return result;
        }

        /// <summary>
        /// Организует ввод целого числа типа long.
        /// </summary>
        /// <returns>Введённое целое число.</returns>
        public long GetLong()
        {
            string input = "";
            while (true)
            {
                input = Console.ReadLine();

                try
                {
                    return Convert.ToInt64(input);
                }
                catch (FormatException)
                {
                    ScreenUtils.PrintError("\tНекорректный ввод :(");
                    ScreenUtils.Paint("\tПовторите ввод >> ", Color.Yellow);
                }
                catch (OverflowException)
                {
                    ScreenUtils.PrintError("\tСлишком большое число :(");
                    ScreenUtils.Paint("\tПовторите ввод >> ", Color.Yellow);
                }
            }
        }

        /// <summary>
        /// Организует ввод вещественного числа одинарной точности.
        /// </summary>
        /// <returns>Введённое вещественное число.</returns>
        public float GetFloat()
        {
            string input = "";
            while (true)
            {
                input = Console.ReadLine();
                input = input.Replace('.', ',');

                try
                {
                    return Convert.ToSingle(input);
                }
                catch (FormatException)
                {
                    ScreenUtils.PrintError("\tНекорректный ввод :(");
                    ScreenUtils.Paint("\tПовторите ввод >> ", Color.Yellow);
                }
                catch (OverflowException)
                {
                    ScreenUtils.PrintError("\tСлишком большое число :(");
                    ScreenUtils.Paint("\tПовторите ввод >> ", Color.Yellow);
                }
            }
        }

        /// <summary>
        /// Организует ввод вещественного числа двойной точности.
        /// </summary>
        /// <returns>Введённое вещественное число.</returns>
        public double GetDouble()
        {
            string input = "";
            while (true)
            {
                input = Console.ReadLine();
                input = input.Replace('.', ',');

                try
                {
                    return Convert.ToDouble(input);
                }
                catch (FormatException)
                {
                    ScreenUtils.PrintError("\tНекорректный ввод :(");
                    ScreenUtils.Paint("\tПовторите ввод >> ", Color.Yellow);
                }
                catch (OverflowException)
                {
                    ScreenUtils.PrintError("\tСлишком большое число :(");
                    ScreenUtils.Paint("\tПовторите ввод >> ", Color.Yellow);
                }
            }
        }

        /// <summary>
        /// Организует ввод одного символа с клавиатуры.
        /// </summary>
        /// <returns>Введённый символ.</returns>
        public char GetChar()
        {
            string input = "";

            while (true)
            {
                input = Console.ReadLine();

                if (input.Length == 1)
                {
                    return Convert.ToChar(input);
                }

                ScreenUtils.PrintError("\tНужно ввести один символ :(");
                ScreenUtils.Paint("\tПовторите ввод >> ", Color.Yellow);
            }
        }

        /// <summary>
        /// Организует ввод непустой строки с удалением
        /// начальных и конечных пробелов.
        /// </summary>
        /// <returns>Проверенная строка.</returns>
        public string GetString()
        {
            string input = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(input))
            {
                ScreenUtils.PrintError("\tСтрока не может быть пустой :(");
                ScreenUtils.Paint("\tПовторите ввод >> ", Color.Yellow);

                input = Console.ReadLine();
            }

            return input.Trim();
        }
    }
}