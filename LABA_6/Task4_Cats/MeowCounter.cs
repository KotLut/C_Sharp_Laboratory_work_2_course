namespace LABA_6
{
    /// <summary>
    /// Реализует паттерн Декоратор для подсчёта
    /// количества мяуканий объекта.
    /// </summary>
    internal class MeowCounter : IMeowable
    {
        private IMeowable _meowable;
        private int _count;

        /// <summary>
        /// Создаёт счётчик для указанного мяукающего объекта.
        /// </summary>
        /// <param name="meowable">Объект, мяуканья которого подсчитываются.</param>
        public MeowCounter(IMeowable meowable)
        {
            _meowable = meowable;
            _count = 0;
        }

        /// <summary>
        /// Создаёт копию счётчика для того же объекта.
        /// </summary>
        /// <param name="counter">Копируемый счётчик.</param>
        public MeowCounter(MeowCounter counter)
        {
            _meowable = counter._meowable;
            _count = counter._count;
        }

        /// <summary>
        /// Возвращает количество зарегистрированных мяуканий.
        /// </summary>
        public int Count
        {
            get
            {
                return _count;
            }
        }

        /// <summary>
        /// Вызывает мяуканье объекта и увеличивает счётчик.
        /// </summary>
        public void meow()
        {
            _meowable.meow();
            _count++;
        }

        /// <summary>
        /// Возвращает строковое представление объекта
        /// с количеством его мяуканий.
        /// </summary>
        /// <returns>Информация об объекте и количестве мяуканий.</returns>
        public override string ToString()
        {
            return $"{_meowable}. Количество мяуканий: {_count}";
        }
    }
}