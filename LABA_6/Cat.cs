using System;

namespace LABA_6
{
    /// <summary>
    /// Представляет кота, имеющего имя и способного мяукать.
    /// </summary>
    internal class Cat : IMeowable
    {
        private string _name;

        /// <summary>
        /// Создаёт кота с указанным именем.
        /// </summary>
        /// <param name="name">Имя кота.</param>
        public Cat(string name)
        {
            _name = name;
        }

        /// <summary>
        /// Создаёт копию существующего кота.
        /// </summary>
        /// <param name="cat">Копируемый кот.</param>
        public Cat(Cat cat)
        {
            _name = cat._name;
        }

        /// <summary>
        /// Возвращает или устанавливает имя кота.
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
            }
        }

        /// <summary>
        /// Выводит однократное мяуканье кота.
        /// </summary>
        public void meow()
        {
            meow(1);
        }

        /// <summary>
        /// Выводит мяуканье кота указанное количество раз.
        /// </summary>
        /// <param name="count">Количество мяуканий.</param>
        public void meow(int count)
        {
            Console.WriteLine($"\t{_name}: {GetMeowText(count)}");
        }

        /// <summary>
        /// Формирует строку из указанного количества мяуканий.
        /// </summary>
        /// <param name="count">Количество мяуканий.</param>
        /// <returns>Строка с мяуканьем кота.</returns>
        public string GetMeowText(int count)
        {
            string text = "мяу";
            int i = 0;

            for (i = 1; i < count; i++)
            {
                text += "-мяу";
            }

            return text + "!";
        }

        /// <summary>
        /// Возвращает строковое представление кота.
        /// </summary>
        /// <returns>Название сущности и имя кота.</returns>
        public override string ToString()
        {
            return $"кот: {_name}";
        }
    }
}
