namespace LABA_6
{
    /// <summary>
    /// Реализует паттерн Декоратор для кэширования
    /// вещественного значения дроби.
    /// </summary>
    internal class CachedFraction : IFraction
    {
        private IFraction _fraction;
        private double _cachedValue;
        private bool _isCached;
        private int _calculationCount;

        /// <summary>
        /// Создаёт кэшируемую дробь со значением 0/1.
        /// </summary>
        public CachedFraction()
        {
            _fraction = new Fraction();
            _cachedValue = 0;
            _isCached = false;
            _calculationCount = 0;
        }

        /// <summary>
        /// Создаёт кэшируемую копию переданной дроби.
        /// </summary>
        /// <param name="fraction">Исходная дробь.</param>
        public CachedFraction(Fraction fraction)
        {
            _fraction = new Fraction(fraction);
            _cachedValue = 0;
            _isCached = false;
            _calculationCount = 0;
        }

        /// <summary>
        /// Создаёт независимую копию кэшируемой дроби.
        /// </summary>
        /// <param name="fraction">Копируемая дробь.</param>
        public CachedFraction(CachedFraction fraction)
        {
            _fraction = new Fraction((Fraction)fraction._fraction);
            _cachedValue = fraction._cachedValue;
            _isCached = fraction._isCached;
            _calculationCount = fraction._calculationCount;
        }

        /// <summary>
        /// Возвращает количество фактических вычислений.
        /// </summary>
        public int CalculationCount
        {
            get
            {
                return _calculationCount;
            }
        }

        /// <summary>
        /// Возвращает состояние кэша дроби.
        /// </summary>
        public bool IsCached
        {
            get
            {
                return _isCached;
            }
        }

        /// <summary>
        /// Возвращает сохранённое значение дроби или вычисляет
        /// его при отсутствии актуального результата.
        /// </summary>
        /// <returns>Вещественное значение дроби.</returns>
        public double GetValue()
        {
            if (!_isCached)
            {
                _cachedValue = _fraction.GetValue();
                _isCached = true;
                _calculationCount++;
            }

            return _cachedValue;
        }

        /// <summary>
        /// Изменяет значения числителя и знаменателя
        /// и сбрасывает состояние кэша.
        /// </summary>
        /// <param name="numerator">Новый числитель.</param>
        /// <param name="denominator">Новый знаменатель.</param>
        public void SetFraction(int numerator, int denominator)
        {
            _fraction.SetFraction(numerator, denominator);
            _isCached = false;
        }

        /// <summary>
        /// Возвращает строковое представление дроби.
        /// </summary>
        /// <returns>Дробь в формате числитель/знаменатель.</returns>
        public override string ToString()
        {
            return $"{_fraction}";
        }
    }
}