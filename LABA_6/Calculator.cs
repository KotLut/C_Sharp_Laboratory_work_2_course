using System;

namespace LABA_6
{
    /// <summary>
    /// Представляет арифметическую операцию над двумя целыми числами.
    /// </summary>
    /// <param name="a">Первое число.</param>
    /// <param name="b">Второе число.</param>
    /// <returns>Результат арифметической операции.</returns>
    public delegate int MathOperation(int a, int b);

    /// <summary>
    /// Содержит методы выполнения арифметических операций.
    /// </summary>
    internal static class Calculator
    {
        /// <summary>
        /// Выполняет сложение двух целых чисел.
        /// </summary>
        /// <param name="a">Первое слагаемое.</param>
        /// <param name="b">Второе слагаемое.</param>
        /// <returns>Сумма чисел.</returns>
        public static int Add(int a, int b)
        {
            return checked(a + b);
        }

        /// <summary>
        /// Выполняет вычитание двух целых чисел.
        /// </summary>
        /// <param name="a">Уменьшаемое.</param>
        /// <param name="b">Вычитаемое.</param>
        /// <returns>Разность чисел.</returns>
        public static int Subtract(int a, int b)
        {
            return checked(a - b);
        }

        /// <summary>
        /// Выполняет умножение двух целых чисел.
        /// </summary>
        /// <param name="a">Первый множитель.</param>
        /// <param name="b">Второй множитель.</param>
        /// <returns>Произведение чисел.</returns>
        public static int Multiply(int a, int b)
        {
            return checked(a * b);
        }

        /// <summary>
        /// Выполняет переданную арифметическую операцию.
        /// </summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        /// <param name="op">Выполняемая операция.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static int Calculate(int a, int b, MathOperation op)
        {
            return op(a, b);
        }
    }
}