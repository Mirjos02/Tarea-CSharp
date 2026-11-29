using System;

class Program
{
    static void Main()
    {
        // Arreglos unidimensionales para almacenar datos de 10 estudiantes
        string[] nombres = new string[10];
        double[] practicas = new double[10];
        double[] parciales = new double[10];
        double[] examenFinal = new double[10];
        double[] promedios = new double[10];

        int aprobados = 0;
        int reprobados = 0;

        Console.WriteLine("=== REGISTRO DE CALIFICACIONES DE ESTUDIANTES ===");

        // Ciclo for para solicitar los datos y calcular promedios
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine("\nEstudiante #" + (i + 1));
            Console.Write("Nombre del estudiante: ");
            nombres[i] = Console.ReadLine();

            Console.Write("Calificación de práctica: ");
            practicas[i] = double.Parse(Console.ReadLine());

            Console.Write("Calificación de parcial: ");
            parciales[i] = double.Parse(Console.ReadLine());

            Console.Write("Calificación de examen final: ");
            examenFinal[i] = double.Parse(Console.ReadLine());

            // Operación secuencial para calcular el promedio
            promedios[i] = (practicas[i] + parciales[i] + examenFinal[i]) / 3;
        }

        Console.WriteLine("\n=== REPORTE DE RENDIMIENTO ACADÉMICO ===");

        // Ciclo for para mostrar resultados y contar aprobados y reprobados
        for (int i = 0; i < 10; i++)
        {
            string resultado = "";

            // Estructura selectiva para determinar aprobación (mínimo 70)
            if (promedios[i] >= 70)
            {
                resultado = "Aprobado";
                aprobados++;
            }
            else
            {
                resultado = "Reprobado";
                reprobados++;
            }

            Console.WriteLine("Estudiante: " + nombres[i] +
                              " | Práctica: " + practicas[i] +
                              " | Parcial: " + parciales[i] +
                              " | Final: " + examenFinal[i] +
                              " | Promedio: " + promedios[i] +
                              " | Resultado: " + resultado);
        }

        Console.WriteLine("\n=== RESUMEN FINAL ===");
        Console.WriteLine("Total de estudiantes aprobados: " + aprobados);
        Console.WriteLine("Total de estudiantes reprobados: " + reprobados);
    }
}