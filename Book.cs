using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectAndDevelopPP6
{
    internal class Book
    {
        public string title = "Неизвестно";
        public string author = "Неизвестен";
        public int year = 0;
        public Book(string title, string author, int year)
        {
            this.title = title;
            this.author = author;
            this.year = year;
        }
        public string DisplayInfo()
        {
            return $"Название: {this.title}, Автор: {this.author}, Год {this.year}";
        }
    }
}
