using System;

class Program
{
    static void Main()
    {
        // Arreglos unidimensionales para estudiantes y asignaturas
        string[] estudiantes = new string[5];
        string[] asignaturas = { "Matemáticas", "Programación", "Base de Datos", "Redes" };

        // Matriz bidimensional de 5 filas (estudiantes) y 4 columnas (asignaturas)
        double[,] calificaciones = new double[5, 4];

        double[] promediosEstudiantes = new double[5];
        double[] promediosAsignaturas = new double[4];

        Console.WriteLine("=== REGISTRO DE CALIFICACIONES POR ASIGNATURA ===");

        // Ciclos for anidados para registrar nombres y calificaciones
        for (int f = 0; f < 5; f++)
        {
            Console.Write("\nNombre del estudiante #" + (f + 1) + ": ");
            estudiantes[f] = Console.ReadLine();

            double sumaEstudiante = 0;

            for (int c = 0; c < 4; c++)
            {
                Console.Write("Calificación en " + asignaturas[c] + ": ");
                calificaciones[f, c] = double.Parse(Console.ReadLine());
                sumaEstudiante = sumaEstudiante + calificaciones[f, c];
            }

            promediosEstudiantes[f] = sumaEstudiante / 4;
        }

        // Calcular promedio general de cada asignatura
        for (int c = 0; c < 4; c++)
        {
            double sumaAsignatura = 0;

            for (int f = 0; f < 5; f++)
            {
                sumaAsignatura = sumaAsignatura + calificaciones[f, c];
            }

            promediosAsignaturas[c] = sumaAsignatura / 5;
        }

        // Mostrar tabla con estudiantes, calificaciones, promedio y estado
        Console.WriteLine("\n=== TABLA DE CALIFICACIONES ===");
        Console.WriteLine("Estudiante\tMat.\tProg.\tBD\tRedes\tProm.\tEstado");
        Console.WriteLine("----------------------------------------------------------------");

        for (int f = 0; f < 5; f++)
        {
            string estado = "";
            if (promediosEstudiantes[f] >= 70)
            {
                estado = "Aprobado";
            }
            else
            {
                estado = "Reprobado";
            }

            Console.Write(estudiantes[f] + "\t\t");
            for (int c = 0; c < 4; c++)
            {
                Console.Write(calificaciones[f, c] + "\t");
            }
            Console.WriteLine(promediosEstudiantes[f] + "\t" + estado);
        }

        // Mostrar promedios por asignatura e identificar la más alta
        Console.WriteLine("\n=== PROMEDIO GENERAL POR ASIGNATURA ===");
        double mayorPromedioAsignatura = promediosAsignaturas[0];
        string asignaturaMayor = asignaturas[0];

        for (int c = 0; c < 4; c++)
        {
            Console.WriteLine(asignaturas[c] + ": " + promediosAsignaturas[c]);

            if (promediosAsignaturas[c] > mayorPromedioAsignatura)
            {
                mayorPromedioAsignatura = promediosAsignaturas[c];
                asignaturaMayor = asignaturas[c];
            }
        }

        Console.WriteLine("\nAsignatura con el promedio general más alto: " + asignaturaMayor +
                          " (" + mayorPromedioAsignatura + ")");
    }
}