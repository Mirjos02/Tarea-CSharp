using System;

class Program
{
    static void Main()
    {
        // Arreglos unidimensionales para 10 productos
        string[] productos = new string[10];
        int[] cantidades = new int[10];
        double[] precios = new double[10];
        double[] valoresTotales = new double[10];

        double valorTotalInventario = 0;

        Console.WriteLine("=== SISTEMA DE CONTROL DE INVENTARIO ===");

        // Solicitar datos de los 10 productos
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine("\nProducto #" + (i + 1));
            Console.Write("Nombre del producto: ");
            productos[i] = Console.ReadLine();

            Console.Write("Cantidad disponible: ");
            cantidades[i] = int.Parse(Console.ReadLine());

            Console.Write("Precio de compra (RD$): ");
            precios[i] = double.Parse(Console.ReadLine());

            // Cálculo secuencial del valor por producto y acumulado general
            valoresTotales[i] = cantidades[i] * precios[i];
            valorTotalInventario = valorTotalInventario + valoresTotales[i];
        }

        Console.WriteLine("\n=== LISTADO GENERAL DE INVENTARIO ===");

        // Mostrar listado y clasificar existencias
        for (int i = 0; i < 10; i++)
        {
            string estado = "";

            // Estructura selectiva if / else if / else
            if (cantidades[i] < 5)
            {
                estado = "Existencia crítica";
            }
            else if (cantidades[i] <= 20)
            {
                estado = "Existencia normal";
            }
            else
            {
                estado = "Existencia suficiente";
            }

            Console.WriteLine("Producto: " + productos[i] +
                              " | Cantidad: " + cantidades[i] +
                              " | Precio: RD$" + precios[i] +
                              " | Valor total: RD$" + valoresTotales[i] +
                              " | Estado: " + estado);
        }

        Console.WriteLine("\n=== VALOR ECONÓMICO TOTAL ===");
        Console.WriteLine("Valor económico total del inventario: RD$" + valorTotalInventario);
    }
}