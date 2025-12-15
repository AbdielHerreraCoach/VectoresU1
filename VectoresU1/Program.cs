using System;
using VectoresU1;

class Program
{
    static void Main()
    {
        Console.WriteLine("Cuantos elementos");
        int n = int.Parse(Console.ReadLine());

        int[] vector = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Que valor tendra el elemento {i+1}");
            vector[i] = int.Parse(Console.ReadLine());
        }

        string resultado = VectorHelper.MostrarVector(vector);

        Console.WriteLine(resultado);
        Console.ReadKey();
    }
}
