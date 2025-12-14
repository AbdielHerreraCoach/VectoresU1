using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese el tamaño del vector: ");
        int n = int.Parse(Console.ReadLine());

        int[] vector = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Ingrese el valor del elemento {i + 1}: ");
            vector[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Elementos del vector:");
        for (int i = 0; i < n; i++)
        {
            Console.Write(vector[i] + " ");
        }

        Console.ReadKey();
    }
}
