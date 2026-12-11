namespace dz9._1
{
    internal class Program
    {
        

        static void ShowTime()
        {
            Console.WriteLine($"{DateTime.Now:HH:mm}");
        }
        static void ShowDate()
        {
            Console.WriteLine($"{DateTime.Now:dd.MM.yyyy}");
        }
        static void ShowDayOfWeek()
        {
            Console.WriteLine($"{DateTime.Now.DayOfWeek}");
        }

        static double CalculateTriangleArea(double l, double h)
        {
            if (l < 0 || h < 0) { return 0;}
            return 0.5 * l * h;
        }
        static double CalculateRectangleArea(double w, double h)
        {
            if (w < 0 || h < 0) { return 0; }
            return w * h;
        }
        static void Main(string[] args)
        {
            Action[] act = { ShowTime, ShowDate, ShowDayOfWeek };
            Func<double, double, double>[] func = { CalculateTriangleArea, CalculateRectangleArea};
            foreach (var item in act)
            {
                Console.Write($"{item.Method.Name}: ");
                item();
                Console.WriteLine();
            }

            foreach (var item in func)
            {
                Console.WriteLine($"{item.Method.Name}(5.4, 7.3): {item(5.4, 7.3)}\n");
            }
        }
    }
}
