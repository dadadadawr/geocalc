using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geocalc
{
    abstract class Figure : ICostable
    {

        public string Name { get; set; }
        public string Color { get; set; }

        public abstract double GetArea();

        public abstract double GetPerimeter();

        public virtual string GetInfo()
        {
            return $"Фигура: {GetType().Name}, Название: {Name}, Цвет: {Color}, " +
                   $"Площадь: {GetArea():F2}, Периметр: {GetPerimeter():F2}";
        }

        public double CalculateMaterialCost(double pricePerUnit)
        {
            return GetArea() * pricePerUnit;
        }

        public static bool operator >(Figure f1, Figure f2)
        {
            return f1.GetArea() > f2.GetArea();
        }

        public static bool operator <(Figure f1, Figure f2)
        {
            return f1.GetArea() < f2.GetArea();
        }

        public static double operator +(Figure f1, Figure f2)
        {
            return f1.GetPerimeter() + f2.GetPerimeter();
        }
        public static bool operator ==(Figure f1, Figure f2)
        {
            if (ReferenceEquals(f1, f2))
                return true;

            if (f1 is null || f2 is null)
                return false;

            double diff = f1.GetArea() - f2.GetArea();
            return diff < 0.01 && diff > -0.01;
        }

        public static bool operator !=(Figure f1, Figure f2)
        {
            return !(f1 == f2);

        }
        public override bool Equals(object obj)
        {
            if (obj is Figure figure)
            {
                return this == figure;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return GetArea().GetHashCode();
        }
    }
}
