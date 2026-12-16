using System;

namespace LABA_6
{
    /// <summary>
    /// Представляет робота-кота, способного имитировать мяуканье.
    /// </summary>
    internal class RobotCat : IMeowable
    {
        private string _model;

        /// <summary>
        /// Создаёт робота-кота стандартной модели.
        /// </summary>
        public RobotCat()
        {
            _model = "МЯУ-3000";
        }

        /// <summary>
        /// Создаёт робота-кота указанной модели.
        /// </summary>
        /// <param name="model">Название модели.</param>
        public RobotCat(string model)
        {
            _model = model;
        }

        /// <summary>
        /// Создаёт копию робота-кота.
        /// </summary>
        /// <param name="robot">Копируемый робот-кот.</param>
        public RobotCat(RobotCat robot)
        {
            _model = robot._model;
        }

        /// <summary>
        /// Возвращает или устанавливает модель робота-кота.
        /// </summary>
        public string Model
        {
            get
            {
                return _model;
            }
            set
            {
                _model = value;
            }
        }

        /// <summary>
        /// Имитирует мяуканье робота-кота.
        /// </summary>
        public void meow()
        {
            Console.WriteLine($"\t{_model}: БИП-МЯУ!");
        }

        /// <summary>
        /// Возвращает строковое представление робота-кота.
        /// </summary>
        /// <returns>Тип устройства и название модели.</returns>
        public override string ToString()
        {
            return $"Робот-кот: {_model}";
        }
    }
}