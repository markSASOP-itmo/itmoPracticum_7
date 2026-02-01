internal class Program
{
    private static void Main(string[] args)
    {
        void compaTriangles(double a1Side, double b1Side, double c1Side, double a2Side, double b2Side, double c2Side)
        {
            double P1 = a1Side + b1Side + c1Side;
            double S1 = Math.Sqrt(P1 * (P1 - a1Side) * (P1 - b1Side) * (P1 - c1Side));

            double P2 = a2Side + b2Side + c2Side;
            double S2 = Math.Sqrt(P2 * (P2 - a2Side) * (P2 - b2Side) * (P2 - c2Side));

            if (S1 > S2)
            {
                Console.WriteLine("Площадь первого треугольника больше");
            }
            else if (S2 > S1)
            {
                Console.WriteLine("Площадь второго треугольника больше");
            }
            else
            {
                Console.WriteLine("Площади одинаковые");
            }
        }

        Console.WriteLine("Вводите стороны треугольников");
        double a1 = Convert.ToDouble(Console.ReadLine());
        double b1Side = Convert.ToDouble(Console.ReadLine());
        double c1Side = Convert.ToDouble(Console.ReadLine());
        double a2Side = Convert.ToDouble(Console.ReadLine());
        double b2Side = Convert.ToDouble(Console.ReadLine());
        double c2Side = Convert.ToDouble(Console.ReadLine());


        compaTriangles(a1, b1Side, c1Side, a2Side, b2Side, c2Side);
    }
    
}