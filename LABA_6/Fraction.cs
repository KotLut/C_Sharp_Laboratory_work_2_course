using System;

namespace LABA_6
{
    /// <summary>
    /// Представляет обыкновенную дробь с целыми числителем
    /// и положительным знаменателем.
    /// </summary>
    internal class Fraction : ICloneable, IFraction
    {
        private int _numerator;
        private int _denominator;

        /// <summary>
        /// Создаёт дробь со значением 0/1.
        /// </summary>
        public Fraction()
        {
            _numerator = 0;
            _denominator = 1;
        }

        /// <summary>
        /// Создаёт дробь с указанными числителем и знаменателем.
        /// </summary>
        /// <param name="numerator">Числитель.</param>
        /// <param name="denominator">Знаменатель.</param>
        public Fraction(int numerator, int denominator)
        {
            SetFraction(numerator, denominator);
        }

        /// <summary>
        /// Создаёт копию существующей дроби.
        /// </summary>
        /// <param name="fraction">Копируемая дробь.</param>
        public Fraction(Fraction fraction)
        {
            _numerator = fraction._numerator;
            _denominator = fraction._denominator;
        }

        /// <summary>
        /// Возвращает числитель дроби.
        /// </summary>
        public int Numerator
        {
            get
            {
                return _numerator;
            }
        }

        /// <summary>
        /// Возвращает знаменатель дроби.
        /// </summary>
        public int Denominator
        {
            get
            {
                return _denominator;
            }
        }

        /// <summary>
        /// Вычисляет вещественное значение дроби.
        /// </summary>
        /// <returns>Результат деления числителя на знаменатель.</returns>
        public double GetValue()
        {
            return (double)_numerator / _denominator;
        }

        /// <summary>
        /// Устанавливает значения числителя и знаменателя дроби.
        /// </summary>
        /// <param name="numerator">Новый числитель.</param>
        /// <param name="denominator">Новый знаменатель.</param>
        /// <exception cref="DivideByZeroException">
        /// Знаменатель равен нулю.
        /// </exception>
        public void SetFraction(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new DivideByZeroException("Знаменатель не может быть равен нулю!");
            }

            if (denominator < 0)
            {
                numerator = checked(-numerator);
                denominator = checked(-denominator);
            }

            _numerator = numerator;
            _denominator = denominator;
        }

        /// <summary>
        /// Выполняет сложение двух дробей.
        /// </summary>
        public static Fraction operator +(Fraction first, Fraction second)
        {
            int numerator = checked(first._numerator * second._denominator
                + second._numerator * first._denominator);

            int denominator = checked(first._denominator * second._denominator);

            return new Fraction(numerator, denominator);
        }

        /// <summary>
        /// Выполняет вычитание двух дробей.
        /// </summary>
        public static Fraction operator -(Fraction first, Fraction second)
        {
            int numerator = checked(first._numerator * second._denominator
                - second._numerator * first._denominator);

            int denominator = checked(first._denominator * second._denominator);

            return new Fraction(numerator, denominator);
        }

        /// <summary>
        /// Выполняет умножение двух дробей.
        /// </summary>
        public static Fraction operator *(Fraction first, Fraction second)
        {
            int numerator = checked(first._numerator * second._numerator);
            int denominator = checked(first._denominator * second._denominator);

            return new Fraction(numerator, denominator);
        }

        /// <summary>
        /// Выполняет деление двух дробей.
        /// </summary>
        public static Fraction operator /(Fraction first, Fraction second)
        {
            if (second._numerator == 0)
            {
                throw new DivideByZeroException("Деление на ноль невозможно!");
            }

            int numerator = checked(first._numerator * second._denominator);
            int denominator = checked(first._denominator * second._numerator);

            return new Fraction(numerator, denominator);
        }

        /// <summary>
        /// Выполняет сложение дроби и целого числа.
        /// </summary>
        public static Fraction operator +(Fraction fraction, int number)
        {
            return fraction + new Fraction(number, 1);
        }

        /// <summary>
        /// Выполняет вычитание целого числа из дроби.
        /// </summary>
        public static Fraction operator -(Fraction fraction, int number)
        {
            return fraction - new Fraction(number, 1);
        }

        /// <summary>
        /// Выполняет умножение дроби на целое число.
        /// </summary>
        public static Fraction operator *(Fraction fraction, int number)
        {
            return fraction * new Fraction(number, 1);
        }

        /// <summary>
        /// Выполняет деление дроби на целое число.
        /// </summary>
        public static Fraction operator /(Fraction fraction, int number)
        {
            return fraction / new Fraction(number, 1);
        }

        /// <summary>
        /// Создаёт независимую копию дроби.
        /// </summary>
        /// <returns>Новый объект с такими же значениями полей.</returns>
        public object Clone()
        {
            return new Fraction(this);
        }

        /// <summary>
        /// Сравнивает дроби по значениям числителей и знаменателей.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>True, если значения полей дробей совпадают.</returns>
        public override bool Equals(object? obj)
        {
            if (!(obj is Fraction))
            {
                return false;
            }

            Fraction fraction = (Fraction)obj;

            return _numerator == fraction._numerator
                && _denominator == fraction._denominator;
        }

        /// <summary>
        /// Возвращает хеш-код дроби на основе значений её полей.
        /// </summary>
        /// <returns>Хеш-код дроби.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(_numerator, _denominator);
        }

        /// <summary>
        /// Возвращает строковое представление дроби.
        /// </summary>
        /// <returns>Дробь в формате числитель/знаменатель.</returns>
        public override string ToString()
        {
            return $"{_numerator}/{_denominator}";
        }
    }
}