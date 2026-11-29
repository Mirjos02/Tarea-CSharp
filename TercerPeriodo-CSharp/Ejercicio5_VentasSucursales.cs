using System;

class Program
{
    static void Main()
    {
        // Arreglos unidimensionales para sucursales, días y acumulados
        string[] sucursales = new string[4];
        string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };

        // Matriz bidimensional de 4 filas (sucursales) y 7 columnas (días)
        double[,] ventas = new double[4, 7];

        double[] totalSucursal = new double[4];
        double[] totalDia = new double[7];
        double totalGeneral = 0;

        Console.WriteLine("=== SISTEMA DE VENTAS SEMANALES POR SUCURSAL ===");

        // Registrar nombre y ventas diarias de cada sucursal
        for (int f = 0; f < 4; f++)
        {
            Console.Write("\nNombre de la sucursal #" + (f + 1) + ": ");
            sucursales[f] = Console.ReadLine();

            double sumaSucursal = 0;

            for (int c = 0; c < 7; c++)
            {
                Console.Write("Ventas del día " + dias[c] + " (RD$): ");
                ventas[f, c] = double.Parse(Console.ReadLine());
                sumaSucursal = sumaSucursal + ventas[f, c];
            }

            totalSucursal[f] = sumaSucursal;
            totalGeneral = totalGeneral + sumaSucursal;
        }

        // Calcular total vendido por cada día
        for (int c = 0; c < 7; c++)
        {
            double sumaDia = 0;

            for (int f = 0; f < 4; f++)
            {
                sumaDia = sumaDia + ventas[f, c];
            }

            totalDia[c] = sumaDia;
        }

        // Mostrar resultados por sucursal y evaluación de meta semanal (RD$100,000)
        Console.WriteLine("\n=== TOTALES Y META SEMANAL POR SUCURSAL ===");
        double mayorVentaSucursal = totalSucursal[0];
        string sucursalLider = sucursales[0];

        for (int f = 0; f < 4; f++)
        {
            string estadoMeta = "";
            if (totalSucursal[f] >= 100000)
            {
                estadoMeta = "Alcanzó la meta semanal";
            }
            else
            {
                estadoMeta = "No alcanzó la meta semanal";
            }

            Console.WriteLine("Sucursal: " + sucursales[f] +
                              " | Total vendido: RD$" + totalSucursal[f] +
                              " | Estado: " + estadoMeta);

            if (totalSucursal[f] > mayorVentaSucursal)
            {
                mayorVentaSucursal = totalSucursal[f];
                sucursalLider = sucursales[f];
            }
        }

        // Mostrar totales por día e identificar el día de mayor venta
        Console.WriteLine("\n=== TOTAL VENDIDO POR DÍA ===");
        double mayorVentaDia = totalDia[0];
        string diaMayor = dias[0];

        for (int c = 0; c < 7; c++)
        {
            Console.WriteLine(dias[c] + ": RD$" + totalDia[c]);

            if (totalDia[c] > mayorVentaDia)
            {
                mayorVentaDia = totalDia[c];
                diaMayor = dias[c];
            }
        }

        Console.WriteLine("\n=== RESUMEN GENERAL ===");
        Console.WriteLine("Total general de todas las sucursales: RD$" + totalGeneral);
        Console.WriteLine("Sucursal con mayores ventas: " + sucursalLider + " (RD$" + mayorVentaSucursal + ")");
        Console.WriteLine("Día con mayor volumen de ventas: " + diaMayor + " (RD$" + mayorVentaDia + ")");
    }
}