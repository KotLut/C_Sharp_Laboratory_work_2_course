namespace LABA_6
{
    /// <summary>
    /// Определяет операции получения и изменения значения дроби.
    /// </summary>
    internal interface IFraction
    {
        /// <summary>
        /// Возвращает вещественное значение дроби.
        /// </summary>
        /// <returns>Результат деления числителя на знаменатель.</returns>
        public double GetValue();

        /// <summary>
        /// Устанавливает числитель и знаменатель дроби.
        /// </summary>
        /// <param name="numerator">Числитель.</param>
        /// <param name="denominator">Знаменатель.</param>
        public void SetFraction(int numerator, int denominator);
    }
}