using System;

class Program
{
    static void Main()
    {
        int cantidad = 0;

        // Validar que la cantidad de estudiantes sea mayor que 0
        while (cantidad <= 0)
        {
            Console.Write("Cantidad de estudiantes: ");
            cantidad = int.Parse(Console.ReadLine());

            if (cantidad <= 0)
            {
                Console.WriteLine("Error: Debe ingresar una cantidad mayor que 0.");
            }
        }

        Console.WriteLine();

        int aprobados = 0;
        int reprobados = 0;

        // Ciclo for para pedir la calificación de cada estudiante
        for (int i = 1; i <= cantidad; i++)
        {
            double nota = -1;

            // Validar que la nota esté entre 0 y 100
            while (nota < 0 || nota > 100)
            {
                Console.Write("Nota " + i + ": ");
                nota = double.Parse(Console.ReadLine());

                if (nota < 0 || nota > 100)
                {
                    Console.WriteLine("Error: La nota debe estar entre 0 y 100.");
                }
            }

            // Evaluar si aprobó o reprobó (70 o más aprueba)
            if (nota >= 70)
            {
                aprobados++;
            }
            else
            {
                reprobados++;
            }
        }

        // Calcular el porcentaje de aprobados
        double porcentaje = (aprobados * 100.0) / cantidad;

        Console.WriteLine();
        Console.WriteLine("Total de estudiantes: " + cantidad);
        Console.WriteLine("Aprobados: " + aprobados);
        Console.WriteLine("Reprobados: " + reprobados);
        Console.WriteLine("Porcentaje de aprobados: " + porcentaje + "%");
    }
}