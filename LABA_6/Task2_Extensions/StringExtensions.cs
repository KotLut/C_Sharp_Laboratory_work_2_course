using System;

namespace LABA_6
{
    /// <summary>
    /// Содержит расширяющие методы для строк.
    /// </summary>
    internal static class StringExtensions
    {
        /// <summary>
        /// Проверяет, является ли строка палиндромом.
        /// </summary>
        /// <param name="text">Проверяемая строка.</param>
        /// <returns>True, если строка является палиндромом, иначе False.</returns>
        public static bool IsPalindrome(this string text)
        {
            int left = 0;
            int right = text.Length - 1;

            while (left < right)
            {
                if (text[left] != text[right])
                {
                    return false;
                }

                left++;
                right--;
            }

            return true;
        }
    }
}