using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public struct Point
    {
        public int X;
        public int Y;

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public double DistanceTo(Point other)
        {
            int dx = X - other.X;
            int dy = Y - other.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }

    public struct Rectangle
    {
        public double Width;
        public double Height;

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public double GetArea()
        {
            return Width * Height;
        }

        public double GetPerimeter()
        {
            return 2 * (Width + Height);
        }
    }

    public struct Book
    {
        public string Title;
        public string Author;
        public int Year;

        public Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }

        public override string ToString()
        {
            return $"{Title} - {Author} ({Year})";
        }
    }

    public struct Color
    {
        public byte R;
        public byte G;
        public byte B;

        public Color(byte r, byte g, byte b)
        {
            R = r;
            G = g;
            B = b;
        }

        public string ToHex()
        {
            return $"#{R:X2}{G:X2}{B:X2}";
        }
    }

    public struct SimpleDate
    {
        public int Day;
        public int Month;
        public int Year;

        public SimpleDate(int day, int month, int year)
        {
            Day = day;
            Month = month;
            Year = year;
        }

        public bool IsLeapYear()
        {
            if (Year % 400 == 0)
            {
                return true;
            }
            if (Year % 100 == 0)
            {
                return false;
            }
            if (Year % 4 == 0)
            {
                return true;
            }
            return false;
        }

        public override string ToString()
        {
            return $"{Day:D2}.{Month:D2}.{Year}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Задание 1: Точка");
            Point p1 = new Point(0, 0);
            Point p2 = new Point(3, 4);
            Console.WriteLine("Первая точка: " + p1);
            Console.WriteLine("Вторая точка: " + p2);
            Console.WriteLine("Расстояние: " + p1.DistanceTo(p2));
            Console.WriteLine();

            Console.WriteLine("Задание 2: Прямоугольник");
            Rectangle rect = new Rectangle(5, 3);
            Console.WriteLine("Площадь: " + rect.GetArea());
            Console.WriteLine("Периметр: " + rect.GetPerimeter());
            Console.WriteLine();

            Console.WriteLine("Задание 3: Книга");
            Book myBook = new Book("Война и мир", "Лев Толстой", 1869);
            Console.WriteLine("Информация: " + myBook);
            Console.WriteLine();

            Console.WriteLine("Задание 5: Цвет");
            Color red = new Color(255, 0, 0);
            Console.WriteLine("Красный в HEX: " + red.ToHex());
            Console.WriteLine();

            Console.WriteLine("Задание 6: Дата");
            SimpleDate date1 = new SimpleDate(29, 2, 2024);
            SimpleDate date2 = new SimpleDate(1, 1, 2023);
            Console.WriteLine("Дата 1: " + date1 + " - Высокосный? " + date1.IsLeapYear());
            Console.WriteLine("Дата 2: " + date2 + " - Высокосный? " + date2.IsLeapYear());

            Console.ReadLine();
        }
    }
}
