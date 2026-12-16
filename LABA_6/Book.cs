using System;

namespace LABA_6
{
    /// <summary>
    /// Представляет книгу с названием, автором и годом издания.
    /// </summary>
    internal class Book
    {
        private string _title;
        private string _author;
        private int _year;

        /// <summary>
        /// Создаёт книгу со значениями по умолчанию.
        /// </summary>
        public Book()
        {
            _title = "Без названия";
            _author = "Неизвестный автор";
            _year = 0;
        }

        /// <summary>
        /// Создаёт книгу с указанными характеристиками.
        /// </summary>
        /// <param name="title">Название книги.</param>
        /// <param name="author">Автор книги.</param>
        /// <param name="year">Год издания.</param>
        public Book(string title, string author, int year)
        {
            _title = title;
            _author = author;
            _year = year;
        }

        /// <summary>
        /// Создаёт копию существующей книги.
        /// </summary>
        /// <param name="book">Копируемая книга.</param>
        public Book(Book book)
        {
            _title = book._title;
            _author = book._author;
            _year = book._year;
        }

        /// <summary>
        /// Возвращает или устанавливает название книги.
        /// </summary>
        public string Title
        {
            get
            {
                return _title;
            }
            set
            {
                _title = value;
            }
        }

        /// <summary>
        /// Возвращает или устанавливает автора книги.
        /// </summary>
        public string Author
        {
            get
            {
                return _author;
            }
            set
            {
                _author = value;
            }
        }

        /// <summary>
        /// Возвращает или устанавливает год издания книги.
        /// </summary>
        public int Year
        {
            get
            {
                return _year;
            }
            set
            {
                _year = value;
            }
        }

        /// <summary>
        /// Возвращает строковое представление книги.
        /// </summary>
        /// <returns>Название, автор и год издания книги.</returns>
        public override string ToString()
        {
            return $"«{_title}», {_author}, {_year} г.";
        }
    }
}