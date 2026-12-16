using System;
using System.Collections.Generic;

namespace LABA_6
{
    /// <summary>
    /// Содержит методы автоматического заполнения исходных данных.
    /// </summary>
    internal static class AutoFill
    {
        private static Book[] _books =
        {
            new Book("1984", "Джордж Оруэлл", 1949),
            new Book("Преступление и наказание", "Фёдор Достоевский", 1866),
            new Book("Капитанская дочка", "Александр Пушкин", 1836),
            new Book("Отцы и дети", "Иван Тургенев", 1862),
            new Book("Хоббит", "Джон Толкин", 1937),
            new Book("Маленький принц", "Антуан де Сент-Экзюпери", 1943),
            new Book("Мёртвые души", "Николай Гоголь", 1842),
            new Book("451 градус по Фаренгейту", "Рэй Брэдбери", 1953),
            new Book("Дюна", "Фрэнк Герберт", 1965),
            new Book("Машина времени", "Герберт Уэллс", 1895)
        };

        private static string[] _words =
        {
            "шалаш", "оно", "потоп", "казак", "довод",
            "радар", "заказ", "кабак", "ротор", "комок",
            "котик", "университет", "программа", "лекция", "пельмени",
            "фотограф", "лабораторная", "студент", "клавиатура", "стипендия"
        };

        private static string[] _catNames =
        {
            "Матроскин", "Мурзик", "Василий", "Пушок", "Снежок",
            "Флекс", "Батон", "ИнноКеНТий", "Персик", "Бублик"
        };

        private static string[] _ownerReplies =
        {
            "Молодец, {0}!",
            "Да, покормлю тебя сейчас, {0}!",
            "{0}, голод не тётка, да?",
            "Кушать, {0}, хочешь?",
            "{0}, ты же только что ел!",
            "И я тебя люблю, {0}!",
            "{0}, дай мне лабораторную доделать!",
            "Ну что опять, {0}?",
            "{0}, я вообще-то на защите!",
            "Да понял я, понял, {0}!",
            "{0}, а ты точно кот?",
            "Тише, {0}, преподаватель слушает!"
        };

        /// <summary>
        /// Создаёт копию случайно выбранной книги.
        /// </summary>
        /// <param name="random">Генератор случайных чисел.</param>
        /// <returns>Случайно выбранная книга.</returns>
        public static Book CreateRandomBook(Random random)
        {
            int index = random.Next(_books.Length);

            return new Book(_books[index]);
        }

        /// <summary>
        /// Генерирует случайное число для калькулятора.
        /// </summary>
        /// <param name="random">Генератор случайных чисел.</param>
        /// <returns>Целое число от -100 до 100.</returns>
        public static int CreateRandomNumber(Random random)
        {
            return random.Next(-100, 101);
        }

        /// <summary>
        /// Выбирает случайное слово для проверки на палиндром.
        /// </summary>
        /// <param name="random">Генератор случайных чисел.</param>
        /// <returns>Случайное слово.</returns>
        public static string CreateRandomWord(Random random)
        {
            int index = random.Next(_words.Length);

            return _words[index];
        }

        /// <summary>
        /// Создаёт список случайных целых чисел.
        /// </summary>
        /// <param name="random">Генератор случайных чисел.</param>
        /// <returns>Список из случайного количества элементов.</returns>
        public static List<int> CreateRandomList(Random random)
        {
            List<int> numbers = new List<int>();

            int count = random.Next(3, 11);
            int i = 0;

            for (i = 0; i < count; i++)
            {
                numbers.Add(random.Next(-50, 51));
            }

            return numbers;
        }

        /// <summary>
        /// Выбирает случайное имя кота.
        /// </summary>
        /// <param name="random">Генератор случайных чисел.</param>
        /// <returns>Случайное имя кота.</returns>
        public static string CreateRandomCatName(Random random)
        {
            int index = random.Next(_catNames.Length);

            return _catNames[index];
        }

        /// <summary>
        /// Формирует случайный ответ хозяина с указанием имени кота.
        /// </summary>
        /// <param name="random">Генератор случайных чисел.</param>
        /// <param name="name">Имя кота.</param>
        /// <returns>Ответ хозяина.</returns>
        public static string CreateRandomOwnerReply(Random random, string name)
        {
            int index = random.Next(_ownerReplies.Length);

            return string.Format(_ownerReplies[index], name);
        }

        /// <summary>
        /// Создаёт случайную ненулевую дробь.
        /// </summary>
        /// <param name="random">Генератор случайных чисел.</param>
        /// <returns>Случайная дробь.</returns>
        public static Fraction CreateRandomFraction(Random random)
        {
            int numerator = 0;
            int denominator = 1;

            do
            {
                numerator = random.Next(-10, 11);
            } while (numerator == 0);

            denominator = random.Next(1, 11);

            return new Fraction(numerator, denominator);
        }
    }
}