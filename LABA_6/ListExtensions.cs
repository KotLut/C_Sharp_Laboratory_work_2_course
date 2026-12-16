using System;
using System.Collections.Generic;

namespace LABA_6
{
    /// <summary>
    /// Содержит расширяющие методы для списков целых чисел.
    /// </summary>
    internal static class ListExtensions
    {
        /// <summary>
        /// Вычисляет сумму чётных элементов списка.
        /// </summary>
        /// <param name="numbers">Список целых чисел.</param>
        /// <returns>Сумма чётных элементов списка.</returns>
        public static long SumEven(this List<int> numbers)
        {
            long sum = 0;

            foreach (int number in numbers)
            {
                if (number % 2 == 0)
                {
                    sum += number;
                }
            }

            return sum;
        }
    }
}