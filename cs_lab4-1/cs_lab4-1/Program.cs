using System;
using System.Text;

namespace cs_lab4
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("добро пожаловать в Point");
            Console.WriteLine("=========================");

            TestConstructors();
            TestDistance();
            TestInput();
            TestComparison();
            TestUnary();
            TestConvert();
            TestBinary();
        }

        static void TestConstructors()
        {
            Point point1 = new Point();
            Console.WriteLine("конструктор по умолчанию: " + point1);

            Point point2 = new Point(3.5, 4.2);
            Console.WriteLine("конструктор с параметрами (3.5, 4.2): " + point2);

            Point point3 = new Point(-2, -3);
            Console.WriteLine("конструктор с отрицательными значениями (-2, -3): " + point3);
        }

        static void TestDistance()
        {
            Point point1 = new Point(0, 0);
            Point point2 = new Point(3, 4);
            Point point3 = new Point(1, 1);

            double distance1 = point1.DistanceTo(point2);
            Console.WriteLine("расстояние от (0,0) до (3,4): " + distance1.ToString("F2"));

            double distance2 = point2.DistanceTo(point3);
            Console.WriteLine("расстояние от (3,4) до (1,1): " + distance2.ToString("F2"));

            double distance3 = point1.DistanceTo(point1);
            Console.WriteLine("расстояние от точки до самой себя: " + distance3.ToString("F2"));

            double invalidDistance = point1.DistanceTo(null);
            if (invalidDistance == -1)
            {
                Console.WriteLine("проверка с null: все правильно");
            }
        }

        static void TestInput()
        {
            Point point1 = GetPointFromUser("первой");
            Point point2 = GetPointFromUser("второй");

            if (point1 != null && point2 != null)
            {
                double distance = point1.DistanceTo(point2);
                Console.WriteLine($"Расстояние между {point1} и {point2} равно {distance:F2}");
            }
        }

        static void TestComparison()
        {
            Point point1 = new Point(2, 3);
            Point point2 = new Point(2, 3);
            Point point3 = new Point(2, 4);

            Console.WriteLine("точка1: " + point1);
            Console.WriteLine("точка2: " + point2);
            Console.WriteLine("точка3: " + point3);

            Console.WriteLine("point1 == point2: " + (point1 == point2));
            Console.WriteLine("point1 == point3: " + (point1 == point3));
            Console.WriteLine("point1 != point3: " + (point1 != point3));

            Console.WriteLine("point1 == null: " + (point1 == null));
        }

        static void TestUnary()
        {
            Point p1 = new Point(2.5, 3.7);
            Console.WriteLine($"исходная точка: {p1}");

            Point p2 = p1++;
            Console.WriteLine($"после p1++: p1 = {p1}, p2 = {p2}");

            Point p3 = ++p1;
            Console.WriteLine($"после ++p1: p1 = {p1}, p3 = {p3}");

            Point p4 = p1--;
            Console.WriteLine($"после p1--: p1 = {p1}, p4 = {p4}");

            Point p5 = --p1;
            Console.WriteLine($"после --p1: p1 = {p1}, p5 = {p5}");
        }

        static void TestConvert()
        {
            Point p = new Point(3.7, 5.2);

            int xInt = (int)p;
            Console.WriteLine($"явное приведение к int: (int)point{p} = {xInt}");

            double yDouble = p;
            Console.WriteLine($"неявное приведение к double: double d = point{p} -> {yDouble}");
        }

        static void TestBinary()
        {
            Point p1 = new Point(0, 0);
            Point p2 = new Point(3, 4);

            double distance = p1 + p2;
            Console.WriteLine($"расстояние через оператор +: {p1} + {p2} = {distance:F2}");

            Point p3 = p1 + 2;
            Console.WriteLine($"точка + число: {p1} + 2 = {p3}");

            Point p4 = 3 + p1;
            Console.WriteLine($"число + точка: 3 + {p1} = {p4}");
        }

        static Point GetPointFromUser(string pointName)
        {
            Console.WriteLine($"введите координаты {pointName} точки:");

            double x = GetValidDouble("X");
            if (double.IsNaN(x))
            {
                return null;
            }

            double y = GetValidDouble("Y");
            if (double.IsNaN(y))
            {
                return null;
            }

            return new Point(x, y);
        }

        static double GetValidDouble(string coordinateName)
        {
            Console.Write($"{coordinateName}: ");
            string input = Console.ReadLine();

            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("пустой ввод. используется 0");
                return 0;
            }

            if (double.TryParse(input, out double result))
            {
                return result;
            }
            else
            {
                Console.WriteLine("некорректное число. используется 0");
                return 0;
            }
        }
    }
}