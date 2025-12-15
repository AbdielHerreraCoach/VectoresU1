using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VectoresU1
{
    internal class VectorHelper
    {
        public static string MostrarVector(int[] vector)
        {
            string salida = "Elementos del vector:\n";

            for (int i = 0; i < vector.Length; i++)
            {
                salida += vector[i] + " ";
            }

            return salida;
        }
    }
}
