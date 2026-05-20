using System.Drawing;

namespace geocalc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FigureStorage storage = new FigureStorage();

            while (true)
            {
                Console.WriteLine("\n1. Добавить фигуру");
                Console.WriteLine("2. Показать все");
                Console.WriteLine("3. Сравнить фигуры");
                Console.WriteLine("4. Стоимость материалов");
                Console.WriteLine("5. Выход");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {

                    case 1:
                        AddFigure(storage);
                        break;
                    case 2:
                        ShowAllFigures(storage);
                        break;
                    case 3:
                        CompareFigures(storage);
                        break;
                    case 4:
                        CalculateMaterialCost(storage);
                        break;
                    case 5:
                        return;

                }

            }



        }

        static void AddFigure(FigureStorage storage)
        {
            Console.Write("Введите название фигуры: ");
            string name = Console.ReadLine();

            Console.Write("Введите цвет: ");
            string color = Console.ReadLine();

            Console.WriteLine("Выберите тип фигуры: 1 - Круг, 2 - Прямоугольник, 3 - Треугольник");
            int figureType = int.Parse(Console.ReadLine());
            Figure figure = null;
            switch (figureType)
            {
                case 1:
                    Circle c = new Circle { Name = name, Color = color };


                    Console.WriteLine("Введите радиус:");
                    c.Radius = double.Parse(Console.ReadLine());
                    figure = c;
                    break;
                case 2:
                    Rectangle r = new Rectangle { Name = name, Color = color };


                    Console.WriteLine("Введите ширину:");
                    r.Width = double.Parse(Console.ReadLine());
                    Console.WriteLine("Введите высоту:");
                    r.Height = double.Parse(Console.ReadLine());
                    figure = r;
                    break;
                case 3:

                    Triangle t = new Triangle { Name = name, Color = color };



                    Console.WriteLine("Введите сторону A:");
                    t.SideA = double.Parse(Console.ReadLine());
                    Console.WriteLine("Введите сторону B:");
                    t.SideB = double.Parse(Console.ReadLine());
                    Console.WriteLine("Введите сторону C:");
                    t.SideC = double.Parse(Console.ReadLine());
                    figure = t;
                    break;
                default:
                    Console.WriteLine("Неверный выбор.");
                    return;
            }
            storage.AddFigure(figure);
            Console.WriteLine("Фигура добавлена.");

        }
        static void ShowAllFigures(FigureStorage storage)
        {
            var figures = storage.GetAll();

            for (int i = 0; i < figures.Length; i++)
            {
                if (figures[i] != null)
                {
                    Console.WriteLine($"{i}: {figures[i].GetInfo()}");
                }
            }
        }

        static void CompareFigures(FigureStorage storage)
        {
            var figures = storage.GetAll();

            Console.Write("Индекс первой фигуры: ");
            int i1 = int.Parse(Console.ReadLine());

            Console.Write("Индекс второй фигуры: ");
            int i2 = int.Parse(Console.ReadLine());

            if (i1 < 0 || i2 < 0 || i1 >= figures.Length || i2 >= figures.Length)
            {
                Console.WriteLine("Неверные индексы");
                return;
            }

            var f1 = figures[i1];
            var f2 = figures[i2];

            if (f1 == null || f2 == null)
            {
                Console.WriteLine("Фигура не найдена");
                return;
            }

            if (f1 > f2)
                Console.WriteLine($"{f1.Name} больше, чем {f2.Name}");
            else if (f1 < f2)
                Console.WriteLine($"{f2.Name} больше, чем {f1.Name}");
            else
                Console.WriteLine($"{f1.Name} равна {f2.Name}");
        }

        static void CalculateMaterialCost(FigureStorage storage)
        {
            Console.Write("Введите цену за м: ");
            double price = double.Parse(Console.ReadLine());

            var figures = storage.GetAll();

            double totalCost = 0;

            double circleTotal = 0;
            double rectangleTotal = 0;
            double triangleTotal = 0;

            Console.WriteLine("\n--- Стоимость каждой фигуры ---");

            for (int i = 0; i < figures.Length; i++)
            {
                var f = figures[i];
                if (f == null) continue;

                double cost = f.CalculateMaterialCost(price);

                Console.WriteLine($"{i}: {f.Name} ({f.GetType().Name}) -> {cost:F2}");

                totalCost += cost;

                if (f is Circle)
                    circleTotal += cost;
                else if (f is Rectangle)
                    rectangleTotal += cost;
                else if (f is Triangle)
                    triangleTotal += cost;
            }

            Console.WriteLine("\n--- Итог по типам фигур ---");

            if (circleTotal > 0)
                Console.WriteLine($"Круги: {circleTotal:F2}");

            if (rectangleTotal > 0)
                Console.WriteLine($"Прямоугольники: {rectangleTotal:F2}");

            if (triangleTotal > 0)
                Console.WriteLine($"Треугольники: {triangleTotal:F2}");

            Console.WriteLine($"\nОБЩАЯ СТОИМОСТЬ: {totalCost:F2}");
        }
    }
}
