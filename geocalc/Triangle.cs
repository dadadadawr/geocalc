using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geocalc
{
    internal class Triangle : Figure
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }
        public override double GetArea()
        {
            double s = GetPerimeter() / 2;
            return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
        }
        public override double GetPerimeter()
        {
            return SideA + SideB + SideC;
        }
        public override string GetInfo()
        {
            return $"{base.GetInfo()}, Sides: {SideA}, {SideB}, {SideC},\nArea: {GetArea():F2}, Perimeter: {GetPerimeter():F2}";
        }
    }
}
