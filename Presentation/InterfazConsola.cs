using System;

namespace PARCIAL2.P3.Presentation
{
    public static class InterfazConsola
    {
        public static void DibujarMatriz(int[,] matriz, int n)
        {
            Console.WriteLine("\n=== MATRIZ DEL RECORRIDO CALCULADO ===");
            
            int i = 0;
            while (i < n)
            {
                int j = 0;
                while (j < n)
                {
                    if (matriz[i, j] == -1)
                        Console.Write("{0,4}", ".");
                    else
                        Console.Write("{0,4}", matriz[i, j]);
                    
                    j++;
                }
                Console.WriteLine();
                i++;
            }
        }
    }
}