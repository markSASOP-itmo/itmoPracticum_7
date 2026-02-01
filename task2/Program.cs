internal class Program
{
    static void Main(string[] args)
    {
        int V=0;
        int S=0;
        int a = Convert.ToInt32(Console.ReadLine());
        

        getVandS(a,out S, out V);
        Console.WriteLine("Площадь поверхности: {0}", V);
        Console.WriteLine("Объём: {0}", S);
    }
    static int getVandS(int a, out int V, out int S)
    {
        V = a * a * a;
        S = a * a * 6;
        return V;
        
    }
}