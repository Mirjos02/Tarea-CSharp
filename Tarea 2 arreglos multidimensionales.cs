using System;

class Program
{
    static void Main()
    {
        // Matriz tridimensional: 3 salas, 4 racks y 5 servidores
        double[,,] temp = new double[3, 4, 5];
        double[] promSala = new double[3];

        Console.WriteLine("--- REGISTRO DE TEMPERATURAS ---");

        // Pedir la temperatura de cada servidor
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("\nSala " + (i + 1));
            for (int j = 0; j < 4; j++)
            {
                Console.WriteLine("Rack " + (j + 1) + ":");
                for (int k = 0; k < 5; k++)
                {
                    Console.Write("Temperatura servidor " + (k + 1) + ": ");
                    temp[i, j, k] = double.Parse(Console.ReadLine());
                }
            }
        }

        // Mostrar temperaturas organizadas por sala y rack
        Console.WriteLine("\n--- TEMPERATURAS REGISTRADAS ---");
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("\nSala " + (i + 1) + ":");
            for (int j = 0; j < 4; j++)
            {
                Console.Write("Rack " + (j + 1) + ": ");
                for (int k = 0; k < 5; k++)
                {
                    Console.Write("S" + (k + 1) + "=" + temp[i, j, k] + "°C  ");
                }
                Console.WriteLine();
            }
        }

        double sumaTotal = 0;
        int criticos = 0;

        double mayor = temp[0, 0, 0];
        int sMayor = 1, rMayor = 1, srvMayor = 1;

        double menor = temp[0, 0, 0];
        int sMenor = 1, rMenor = 1, srvMenor = 1;

        // Calcular promedios, mayor, menor y contar críticos
        for (int i = 0; i < 3; i++)
        {
            double sumaSala = 0;

            for (int j = 0; j < 4; j++)
            {
                for (int k = 0; k < 5; k++)
                {
                    sumaSala = sumaSala + temp[i, j, k];
                    sumaTotal = sumaTotal + temp[i, j, k];

                    if (temp[i, j, k] > mayor)
                    {
                        mayor = temp[i, j, k];
                        sMayor = i + 1;
                        rMayor = j + 1;
                        srvMayor = k + 1;
                    }

                    if (temp[i, j, k] < menor)
                    {
                        menor = temp[i, j, k];
                        sMenor = i + 1;
                        rMenor = j + 1;
                        srvMenor = k + 1;
                    }

                    if (temp[i, j, k] > 27)
                    {
                        criticos++;
                    }
                }
            }

            promSala[i] = sumaSala / 20;
        }

        double promCentro = sumaTotal / 60;

        // Buscar la sala con mayor promedio
        double mayorProm = promSala[0];
        int salaCaliente = 1;

        for (int i = 1; i < 3; i++)
        {
            if (promSala[i] > mayorProm)
            {
                mayorProm = promSala[i];
                salaCaliente = i + 1;
            }
        }

        Console.WriteLine("\n--- RESULTADOS DEL MONITOREO ---");
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Promedio Sala " + (i + 1) + ": " + promSala[i] + " °C");
        }

        Console.WriteLine("Promedio general del centro de datos: " + promCentro + " °C");
        Console.WriteLine("Sala con mayor temperatura promedio: Sala " + salaCaliente + " (" + mayorProm + " °C)");
        Console.WriteLine("Servidor más caliente: Sala " + sMayor + ", Rack " + rMayor + ", Servidor " + srvMayor + " (" + mayor + " °C)");
        Console.WriteLine("Servidor más frío: Sala " + sMenor + ", Rack " + rMenor + ", Servidor " + srvMenor + " (" + menor + " °C)");
        Console.WriteLine("Servidores en estado crítico: " + criticos);

        // Reporte de alertas
        Console.WriteLine("\n--- REPORTE DE ALERTAS ---");
        bool hayAlertas = false;

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                for (int k = 0; k < 5; k++)
                {
                    double t = temp[i, j, k];

                    if (t < 18)
                    {
                        Console.WriteLine("Sala " + (i + 1) + ", Rack " + (j + 1) + ", Servidor " + (k + 1) + ": " + t + " °C - Temperatura baja");
                        hayAlertas = true;
                    }
                    else if (t > 24 && t <= 27)
                    {
                        Console.WriteLine("Sala " + (i + 1) + ", Rack " + (j + 1) + ", Servidor " + (k + 1) + ": " + t + " °C - Advertencia");
                        hayAlertas = true;
                    }
                    else if (t > 27)
                    {
                        Console.WriteLine("Sala " + (i + 1) + ", Rack " + (j + 1) + ", Servidor " + (k + 1) + ": " + t + " °C - Crítica");
                        hayAlertas = true;
                    }
                }
            }
        }

        if (hayAlertas == false)
        {
            Console.WriteLine("No hay alertas. Todos los servidores están en temperatura normal.");
        }
    }
}