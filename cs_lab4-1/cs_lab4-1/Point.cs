using System;

namespace cs_lab4
{
    public class Point
    {
        private double _x;
        private double _y;

        public double X
        {
            get
            {
                return _x;
            }
            set
            { 
                _x = value;
            }
        }

        public double Y
        {
            get 
            {
                return _y;
            }
            set 
            { 
                _y = value;
            }
        }

        public Point()
        {
            _x = 0;
            _y = 0;
        }

        public Point(double x, double y)
        {
            _x = x;
            _y = y;
        }

        public double DistanceTo(Point other)
        {
            if (other == null)
            {
                return -1;
            }

            double deltaX = _x - other._x;
            double deltaY = _y - other._y;

            return Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
        }

        public static Point operator ++(Point p)
        {
            return new Point(p._x + 1, p._y + 1);
        }

        public static Point operator --(Point p)
        {
            return new Point(p._x - 1, p._y - 1);
        }

        public static explicit operator int(Point p)
        {
            return (int)p._x;
        }

        public static implicit operator double(Point p)
        {
            return p._y;
        }

        public static double operator +(Point a, Point b)
        {
            return a.DistanceTo(b);
        }

        public static Point operator +(Point p, int value)
        {
            return new Point(p._x + value, p._y + value);
        }

        public static Point operator +(int value, Point p)
        {
            return p + value;
        }

        public override string ToString()
        {
            return $"({_x}, {_y})";
        }

        public static bool operator ==(Point left, Point right)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }

            if (left is null || right is null)
            {
                return false;
            }

            return left._x == right._x && left._y == right._y;
        }

        public static bool operator !=(Point left, Point right)
        {
            return !(left == right);
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            { 
                return false;
            }

            Point point = (Point)obj;
            return _x == point._x && _y == point._y;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_x, _y);
        }
    }
}