using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geocalc
{
    internal class FigureStorage
    {
        private Figure[] _figures;

        public FigureStorage(int size = 10)
        {
            _figures = new Figure[size];
        }

        public void AddFigure(Figure figure)
        {
            for (int i = 0; i < _figures.Length; i++)
            {
                if (_figures[i] == null)
                {
                    _figures[i] = figure;
                    return;
                }
            }
            Console.WriteLine("Storage is full. Cannot add more figures.");
        }

        public Figure[] GetAll()
        {
            return _figures;
        }

        public double GetTotalArea()
        {
            double totalArea = 0;
            foreach (var figure in _figures)
            {
                if (figure != null)
                {
                    totalArea += figure.GetArea();
                }
            }
            return totalArea;
        }

    }
}
