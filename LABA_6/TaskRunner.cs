using System;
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

            ScreenUtils.PaintHeader("\n\tЗадание 1. Калькулятор");

            int a;
            int b;

            MathOperation addition = new MathOperation(Calculator.Add);
            MathOperation subtraction = new MathOperation(Calculator.Subtract);
            MathOperation multiplication = new MathOperation(Calculator.Multiply);

            ScreenUtils.Paint("\n\tВведите первое число >> ", Color.Cyan);
            a = validator.GetInt();

            ScreenUtils.Paint("\tВведите второе число >> ", Color.Cyan);
            b = validator.GetInt();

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
        /// Запускает демонстрацию расширяющих методов.
        /// </summary>
        public static void RunExtensions()
        {
            ScreenUtils.PaintHeader("\n\tЗадание 2. Расширяющие методы");
        }

        /// <summary>
        /// Запускает демонстрацию анонимных типов.
        /// </summary>
        public static void RunAnonymousTypes()
        {
            ScreenUtils.PaintHeader("\n\tЗадание 3. Анонимные типы");
        }

        /// <summary>
        /// Запускает демонстрацию работы с мяукающими объектами.
        /// </summary>
        public static void RunCats()
        {
            ScreenUtils.PaintHeader("\n\tЗадание 4. Кот");
        }

        /// <summary>
        /// Запускает демонстрацию операций с дробями.
        /// </summary>
        public static void RunFractions()
        {
            ScreenUtils.PaintHeader("\n\tЗадание 5. Дроби");
        }
    }
}