using System;

class Program
{
    static void Main()
    {
        int pares = 0;
        int impares = 0;

        // Ciclo for para solicitar 10 números enteros
        for (int i = 1; i <= 10; i++)
        {
            Console.Write("Número " + i + ": ");
            int numero = int.Parse(Console.ReadLine());

            // Evaluar si el número es par o impar usando el operador módulo
            if (numero % 2 == 0)
            {
                pares++;
            }
            else
            {
                impares++;
            }
        }

        Console.WriteLine();
        Console.WriteLine("Cantidad de pares: " + pares);
        Console.WriteLine("Cantidad de impares: " + impares);
    }
}