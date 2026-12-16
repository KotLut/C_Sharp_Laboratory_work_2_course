using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace LABA_6
{
    /// <summary>
    /// Организует выполнение заданий лабораторной работы.
    /// </summary>
    internal static class TaskRunner
    {
        /// <summary>
        /// Демонстрирует использование делегатов для выполнения
        /// арифметических операций двумя способами.
        /// </summary>
        public static void RunCalculator()
        {
            InputValidator validator = new InputValidator();
            Random random = new Random();

            ScreenUtils.PaintHeader("\n\tЗадание 1. Калькулятор");

            int a;
            int b;
            int mode;

            MathOperation addition = new MathOperation(Calculator.Add);
            MathOperation subtraction = new MathOperation(Calculator.Subtract);
            MathOperation multiplication = new MathOperation(Calculator.Multiply);

            ScreenUtils.Paint("\n\tРежим ввода (1 - вручную, 0 - автозаполнение) >> ", Color.Cyan);
            mode = validator.GetInt(0, 1);

            if (mode == 0)
            {
                a = AutoFill.CreateRandomNumber(random);
                b = AutoFill.CreateRandomNumber(random);

                Console.WriteLine($"\n\tПервое число: {a}");
                Console.WriteLine($"\tВторое число: {b}");
            }
            else
            {
                ScreenUtils.Paint("\n\tВведите первое число >> ", Color.Cyan);
                a = validator.GetInt();

                ScreenUtils.Paint("\tВведите второе число >> ", Color.Cyan);
                b = validator.GetInt();
            }

            try
            {
                ScreenUtils.PaintHeader("\n\t1.1. Базовый делегат\n");

                Console.WriteLine($"\t{a} + {b} = {addition(a, b)}");
                Console.WriteLine($"\t{a} - {b} = {subtraction(a, b)}");
                Console.WriteLine($"\t{a} * {b} = {multiplication(a, b)}");

                ScreenUtils.PaintHeader("\n\t1.2. Делегат как параметр\n");

                Console.WriteLine($"\t{a} + {b} = {Calculator.Calculate(a, b, Calculator.Add)}");
                Console.WriteLine($"\t{a} - {b} = {Calculator.Calculate(a, b, Calculator.Subtract)}");
                Console.WriteLine($"\t{a} * {b} = {Calculator.Calculate(a, b, Calculator.Multiply)}");
            }
            catch (OverflowException)
            {
                ScreenUtils.PrintError("\n\tРезультат операции выходит за пределы типа int :(");
            }
        }

        /// <summary>
        /// Демонстрирует работу расширяющих методов для строки
        /// и списка целых чисел.
        /// </summary>
        /// <summary>
        /// Демонстрирует работу расширяющих методов для строки
        /// и списка целых чисел.
        /// </summary>
        public static void RunExtensions()
        {
            InputValidator validator = new InputValidator();
            Random random = new Random();

            string text;
            List<int> numbers;
            int count;
            int number;
            int i;

            ScreenUtils.PaintHeader("\n\tЗадание 2. Расширяющие методы");

            ScreenUtils.PaintHeader("\n\t2.1. Проверка строки на палиндром\n");

            ScreenUtils.Paint("\tВведите строку (0 - автозаполнение) >> ", Color.Cyan);
            text = validator.GetString();

            if (text == "0")
            {
                text = AutoFill.CreateRandomWord(random);
            }

            Console.WriteLine($"\n\tПроверяемая строка: {text}");

            if (text.IsPalindrome())
            {
                ScreenUtils.PaintLine("\n\tСтрока является палиндромом!", Color.Green);
            }
            else
            {
                ScreenUtils.PaintLine("\n\tСтрока не является палиндромом.", Color.Yellow);
            }

            ScreenUtils.PaintHeader("\n\t2.2. Сумма чётных элементов списка\n");

            ScreenUtils.Paint("\tВведите количество элементов (1-10, 0 - автозаполнение) >> ", Color.Cyan);
            count = validator.GetInt(0, 10);

            if (count == 0)
            {
                numbers = AutoFill.CreateRandomList(random);
            }
            else
            {
                numbers = new List<int>();

                Console.WriteLine();

                for (i = 0; i < count; i++)
                {
                    ScreenUtils.Paint($"\tВведите элемент №{i + 1} >> ", Color.Cyan);
                    number = validator.GetInt();

                    numbers.Add(number);
                }
            }

            Console.Write("\n\tСписок: ");

            foreach (int element in numbers)
            {
                if (element % 2 == 0)
                {
                    ScreenUtils.Paint($"{element} ", Color.Green);
                }
                else
                {
                    Console.Write($"{element} ");
                }
            }

            Console.WriteLine();

            ScreenUtils.Paint("\n\tСумма чётных элементов >> ", Color.Cyan);
            ScreenUtils.PaintLine($"{numbers.SumEven()}", Color.Green);
        }

        /// <summary>
        /// Демонстрирует создание анонимного типа из объекта книги
        /// и массива анонимных объектов со случайными координатами.
        /// </summary>
        public static void RunAnonymousTypes()
        {
            InputValidator validator = new InputValidator();
            Random random = new Random();

            string title;
            string author;
            int year;
            int i;
            Book book;

            ScreenUtils.PaintHeader("\n\tЗадание 3. Анонимные типы");

            ScreenUtils.PaintHeader("\n\t3.1. Анонимный тип из объекта\n");

            ScreenUtils.Paint("\tВведите название книги (0 - сработает автозаполнение) >> ", Color.Cyan);
            title = validator.GetString();

            if (title == "0")
            {
                book = AutoFill.CreateRandomBook(random);
            }
            else
            {
                ScreenUtils.Paint("\tВведите автора книги >> ", Color.Cyan);
                author = validator.GetString();

                ScreenUtils.Paint("\tВведите год издания >> ", Color.Cyan);
                year = validator.GetInt(1, DateTime.Now.Year);

                book = new Book(title, author, year);
            }

            var shortBook = new { book.Title, book.Author };

            ScreenUtils.PaintHeader("\n\tИсходный объект:\n");

            Console.WriteLine($"\t{book}");

            ScreenUtils.PaintHeader("\n\tОбъект анонимного типа:\n");

            Console.WriteLine($"\tНазвание: {shortBook.Title}");
            Console.WriteLine($"\tАвтор: {shortBook.Author}");

            ScreenUtils.PaintHeader("\n\t3.2. Массив анонимных типов\n");

            var points = new[]
            {
        new { X = random.Next(-100, 101), Y = random.Next(-100, 101) },
        new { X = random.Next(-100, 101), Y = random.Next(-100, 101) },
        new { X = random.Next(-100, 101), Y = random.Next(-100, 101) },
        new { X = random.Next(-100, 101), Y = random.Next(-100, 101) },
        new { X = random.Next(-100, 101), Y = random.Next(-100, 101) }
    };

            for (i = 0; i < points.Length; i++)
            {
                Console.WriteLine($"\tТочка №{i + 1}: X = {points[i].X,4}, Y = {points[i].Y,4}");
            }
        }

        /// <summary>
        /// Демонстрирует создание котов и перегрузку методов мяуканья.
        /// </summary>
        public static void RunCats()
        {
            InputValidator validator = new InputValidator();
            Random random = new Random();

            string name;
            int count;
            string reply;

            Cat barsik = new Cat("Барсик");
            Cat cat;

            ScreenUtils.PaintHeader("\n\tЗадание 4. Кот");

            ScreenUtils.PaintHeader("\n\t4.1. Кот мяукает");

            ScreenUtils.DrawCat(Color.Yellow, random);

            ScreenUtils.PaintLine($"\t{barsik}\n", Color.TotalYellow);

            barsik.meow();
            barsik.meow(3);

            ScreenUtils.PaintHeader("\n\tСоздание собственного кота\n");

            ScreenUtils.Paint("\tВведите имя кота (0 - автозаполнение) >> ", Color.Cyan);
            name = validator.GetString();

            if (name == "0")
            {
                name = AutoFill.CreateRandomCatName(random);
                count = random.Next(1, 11);
            }
            else
            {
                ScreenUtils.Paint("\tВведите количество мяуканий (1-10) >> ", Color.Cyan);
                count = validator.GetInt(1, 10);
            }

            cat = new Cat(name);

            ScreenUtils.DrawCat(Color.Green, random);

            ScreenUtils.PaintLine($"\t{cat}", Color.Green);
            ScreenUtils.PaintLine($"\tКоличество мяуканий: {count}\n", Color.Green);

            reply = AutoFill.CreateRandomOwnerReply(random, cat.Name);

            Console.Write("\t");
            ScreenUtils.PaintLine($" {cat.Name}: ", Color.TotalGreen);
            ScreenUtils.PaintLine($"\t- {cat.GetMeowText(count)}", Color.Green);

            Console.Write("\n\t");
            ScreenUtils.PaintLine(" Хозяин: ", Color.TotalCyan);
            ScreenUtils.PaintLine($"\t- {reply}", Color.Cyan);



            ScreenUtils.PaintHeader("\n\n\t---\n\n\t4.2. Интерфейс мяукающих объектов\n");

            RobotCat robot1 = new RobotCat();
            RobotCat robot2 = new RobotCat("КОТОБОТ-2077");

            IMeowable[] meowingObjects =
            {
                barsik,
                cat,
                robot1,
                robot2
            };

            ScreenUtils.PaintLine("\tУчастники кошачьего хора:\n", Color.Yellow);

            foreach (IMeowable item in meowingObjects)
            {
                Console.WriteLine($"\t{item}");
            }

            ScreenUtils.PaintLine("\n\tКошачий хор начинает выступление!\n", Color.Green);

            MeowAll(meowingObjects);

            ScreenUtils.PaintLine("\n\tСпасибо за внимание!\n", Color.Green);



            ScreenUtils.PaintHeader("\n\n\t---\n\n\t4.3. Подсчёт мяуканий\n");

            IMeowable[] candidates =
            {
                barsik,
                cat,
                robot1
            };

            int choice;
            int i;

            Console.WriteLine("\tВыберите объект для наблюдения:\n");

            for (i = 0; i < candidates.Length; i++)
            {
                Console.WriteLine($"\t{i + 1}) {candidates[i]}");
            }

            Console.WriteLine("\n\t0) Автоматический выбор");

            ScreenUtils.Paint("\n\tВаш выбор >> ", Color.Cyan);
            choice = validator.GetInt(0, candidates.Length);

            if (choice == 0)
            {
                choice = random.Next(1, candidates.Length + 1);
            }

            ScreenUtils.PaintLine($"\n\tПод наблюдением: {candidates[choice - 1]}", Color.Yellow);

            MeowCounter counter = new MeowCounter(candidates[choice - 1]);

            candidates[choice - 1] = counter;

            IMeowable[] participants =
            {
                candidates[0],
                candidates[1],
                candidates[2],
                candidates[0],
                candidates[1],
                candidates[0],
                candidates[2],
                candidates[1],
                candidates[0],
                candidates[0]
            };

            ScreenUtils.PaintHeader("\n\tНачинаем наблюдение!\n");

            MeowAll(participants);

            Console.WriteLine();

            ScreenUtils.Paint("\tРезультат наблюдения: ", Color.Cyan);
            ScreenUtils.PaintLine(counter.ToString(), Color.Green);
        }

        /// <summary>
        /// Вызывает мяуканье у каждого переданного объекта.
        /// </summary>
        /// <param name="objects">Массив объектов, способных мяукать.</param>
        private static void MeowAll(IMeowable[] objects)
        {
            foreach (IMeowable item in objects)
            {
                item.meow();
            }
        }

        /// <summary>
        /// Организует ввод дроби с клавиатуры.
        /// </summary>
        /// <param name="validator">Объект проверки вводимых данных.</param>
        /// <param name="number">Порядковый номер дроби.</param>
        /// <returns>Созданная дробь.</returns>
        private static Fraction ReadFraction(InputValidator validator, int number)
        {
            int numerator;
            int denominator;

            ScreenUtils.PaintHeader($"\n\tДробь №{number}\n");

            ScreenUtils.Paint("\tВведите числитель >> ", Color.Cyan);
            numerator = validator.GetInt();

            ScreenUtils.Paint("\tВведите знаменатель >> ", Color.Cyan);
            denominator = validator.GetInt();

            while (denominator == 0)
            {
                ScreenUtils.PrintError("\tЗнаменатель не может быть равен нулю :(");
                ScreenUtils.Paint("\tПовторите ввод >> ", Color.Yellow);

                denominator = validator.GetInt();
            }

            return new Fraction(numerator, denominator);
        }

        /// <summary>
        /// Демонстрирует создание дробей и выполнение
        /// арифметических операций с ними.
        /// </summary>
        public static void RunFractions()
        {
            InputValidator validator = new InputValidator();
            Random random = new Random();

            Fraction f1;
            Fraction f2;
            Fraction f3;
            Fraction result;
            Fraction clone;
            CachedFraction cachedFraction;
            int i;

            int mode;
            int number = 2;

            ScreenUtils.PaintHeader("\n\tЗадание 5. Дроби");

            ScreenUtils.PaintHeader("\n\t5.1. Арифметические операции\n");

            ScreenUtils.Paint("\tРежим ввода (1 - вручную, 0 - автозаполнение) >> ", Color.Cyan);
            mode = validator.GetInt(0, 1);

            try
            {
                if (mode == 0)
                {
                    f1 = AutoFill.CreateRandomFraction(random);
                    f2 = AutoFill.CreateRandomFraction(random);
                    f3 = AutoFill.CreateRandomFraction(random);
                }
                else
                {
                    f1 = ReadFraction(validator, 1);
                    f2 = ReadFraction(validator, 2);
                    f3 = ReadFraction(validator, 3);
                }

                ScreenUtils.PaintHeader("\n\tИсходные дроби:\n");

                Console.WriteLine($"\tf1 = {f1}");
                Console.WriteLine($"\tf2 = {f2}");
                Console.WriteLine($"\tf3 = {f3}");

                ScreenUtils.PaintHeader("\n\tОперации с дробями:\n");

                Console.WriteLine($"\t{f1} + {f2} = {f1 + f2}");
                Console.WriteLine($"\t{f1} - {f2} = {f1 - f2}");
                Console.WriteLine($"\t{f1} * {f2} = {f1 * f2}");

                if (f2.Numerator != 0)
                {
                    Console.WriteLine($"\t{f1} / {f2} = {f1 / f2}");
                }
                else
                {
                    ScreenUtils.PrintError("\tДеление на ноль невозможно :(");
                }

                ScreenUtils.PaintHeader("\n\tОперации с целым числом:\n");

                Console.WriteLine($"\t{f1} + {number} = {f1 + number}");
                Console.WriteLine($"\t{f1} - {number} = {f1 - number}");
                Console.WriteLine($"\t{f1} * {number} = {f1 * number}");
                Console.WriteLine($"\t{f1} / {number} = {f1 / number}");

                ScreenUtils.PaintHeader("\n\tВычисление выражения (f1 + f2) / f3 - 5:\n");

                if (f3.Numerator != 0)
                {
                    result = (f1 + f2) / f3 - 5;

                    ScreenUtils.PaintLine(
                        $"\t({f1} + {f2}) / {f3} - 5 = {result}",
                        Color.Green);
                }
                else
                {
                    ScreenUtils.PrintError("\tВычисление невозможно: третья дробь равна нулю :(");
                }

                ScreenUtils.PaintHeader("\n\n\t---\n\t5.2. Сравнение дробей\n");

                Console.WriteLine($"\tПервая дробь: {f1}");
                Console.WriteLine($"\tВторая дробь: {f2}");

                if (f1.Equals(f2))
                {
                    ScreenUtils.PaintLine("\n\tДроби одинаковые!", Color.Green);
                }
                else
                {
                    ScreenUtils.PaintLine("\n\tДроби различаются!", Color.Yellow);
                }

                ScreenUtils.PaintHeader("\n\n\t---\n\t5.3. Клонирование дроби\n");

                clone = (Fraction)f1.Clone();

                Console.WriteLine($"\tОригинал: {f1}");
                Console.WriteLine($"\tКлон: {clone}");

                Console.WriteLine($"\tСовпадают по значению: {f1.Equals(clone)}");
                Console.WriteLine($"\tОдин и тот же объект: {ReferenceEquals(f1, clone)}");

                ScreenUtils.PaintHeader("\n\tИзменяем значение клона:\n");

                if (f1.Numerator == 7 && f1.Denominator == 13)
                {
                    clone.SetFraction(5, 9);
                }
                else
                {
                    clone.SetFraction(7, 13);
                }

                Console.WriteLine($"\tОригинал: {f1}");
                Console.WriteLine($"\tКлон: {clone}");

                ScreenUtils.PaintLine("\n\tИсходная дробь осталась без изменений!", Color.Green);



                ScreenUtils.PaintHeader("\n\n\t---\n\t5.4. Кэширование дробей\n");

                cachedFraction = new CachedFraction(f1);

                Console.WriteLine($"\tИсходная дробь: {cachedFraction}");
                Console.WriteLine($"\tКэш заполнен: {cachedFraction.IsCached}");

                ScreenUtils.PaintHeader("\n\tТри последовательных обращения:\n");

                for (i = 1; i <= 3; i++)
                {
                    Console.WriteLine($"\tОбращение №{i}: {cachedFraction.GetValue()}");

                    ScreenUtils.PaintLine(
                        $"\tКоличество вычислений: {cachedFraction.CalculationCount}",
                        Color.Green);
                }

                ScreenUtils.PaintHeader("\n\tИзменяем значение дроби:\n");

                if (f1.Numerator == 3 && f1.Denominator == 4)
                {
                    cachedFraction.SetFraction(1, 2);
                }
                else
                {
                    cachedFraction.SetFraction(3, 4);
                }

                Console.WriteLine($"\tНовая дробь: {cachedFraction}");

                ScreenUtils.PaintLine(
                    $"\tКэш заполнен: {cachedFraction.IsCached}",
                    Color.Yellow);

                ScreenUtils.PaintHeader("\n\tПовторные обращения:\n");

                for (i = 1; i <= 2; i++)
                {
                    Console.WriteLine($"\tОбращение №{i}: {cachedFraction.GetValue()}");

                    ScreenUtils.PaintLine(
                        $"\tКоличество вычислений: {cachedFraction.CalculationCount}",
                        Color.Green);
                }

                ScreenUtils.PaintHeader("\n\tРезультат демонстрации:\n");

                Console.WriteLine("\tКоличество обращений: 5");
                Console.WriteLine($"\tКоличество вычислений: {cachedFraction.CalculationCount}");

                ScreenUtils.PaintLine(
                    $"\tПолучено из кэша: {5 - cachedFraction.CalculationCount}",
                    Color.Green);
            }
            catch (DivideByZeroException exception)
            {
                ScreenUtils.PrintError($"\t{exception.Message}");
            }
            catch (OverflowException)
            {
                ScreenUtils.PrintError("\tРезультат выходит за пределы типа int :(");
            }
        }
    }
}