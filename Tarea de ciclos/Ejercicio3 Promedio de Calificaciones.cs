using System;

class Program
{
    static void Main()
    {
        double suma = 0;

        // Ciclo for para solicitar las 5 calificaciones
        for (int i = 1; i <= 5; i++)
        {
            double nota = -1;

            // Validar que la calificación esté entre 0 y 100
            while (nota < 0 || nota > 100)
            {
                Console.Write("Nota " + i + ": ");
                nota = double.Parse(Console.ReadLine());

                if (nota < 0 || nota > 100)
                {
                    Console.WriteLine("Error: La calificación debe estar entre 0 y 100.");
                }
            }

            // Acumular la suma de todas las notas
            suma = suma + nota;
        }

        // Calcular el promedio final
        double promedio = suma / 5;

        Console.WriteLine();
        Console.WriteLine("Total de puntos: " + suma);
        Console.WriteLine("Promedio: " + promedio);
    }
}