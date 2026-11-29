using System;

class Program
{
    static void Main()
    {
        // Arreglos unidimensionales para 8 productos
        string[] productos = new string[8];
        double[] precios = new double[8];
        int[] cantidades = new int[8];
        double[] subtotales = new double[8];
        double[] descuentos = new double[8];
        double[] totales = new double[8];

        double totalGeneral = 0;

        Console.WriteLine("=== CONTROL DE VENTAS DIARIAS ===");

        // Registro de los 8 productos y cálculos por producto
        for (int i = 0; i < 8; i++)
        {
            Console.WriteLine("\nProducto #" + (i + 1));
            Console.Write("Nombre del producto: ");
            productos[i] = Console.ReadLine();

            Console.Write("Precio unitario (RD$): ");
            precios[i] = double.Parse(Console.ReadLine());

            Console.Write("Cantidad vendida: ");
            cantidades[i] = int.Parse(Console.ReadLine());

            // Cálculo secuencial del subtotal
            subtotales[i] = precios[i] * cantidades[i];

            // Estructura selectiva para aplicar 10% si supera RD$5,000
            if (subtotales[i] > 5000)
            {
                descuentos[i] = subtotales[i] * 0.10;
            }
            else
            {
                descuentos[i] = 0;
            }

            totales[i] = subtotales[i] - descuentos[i];
            totalGeneral = totalGeneral + totales[i];
        }

        Console.WriteLine("\n=== DETALLE DE VENTAS REALIZADAS ===");

        double mayorIngreso = totales[0];
        string productoMayor = productos[0];

        for (int i = 0; i < 8; i++)
        {
            Console.WriteLine("Producto: " + productos[i] +
                              " | Precio: RD$" + precios[i] +
                              " | Cantidad: " + cantidades[i] +
                              " | Subtotal: RD$" + subtotales[i] +
                              " | Descuento: RD$" + descuentos[i] +
                              " | Total: RD$" + totales[i]);

            // Evaluar cuál producto generó mayor ingreso
            if (totales[i] > mayorIngreso)
            {
                mayorIngreso = totales[i];
                productoMayor = productos[i];
            }
        }

        Console.WriteLine("\n=== RESUMEN DE VENTAS ===");
        Console.WriteLine("Total general de todas las ventas: RD$" + totalGeneral);
        Console.WriteLine("Producto con mayor ingreso: " + productoMayor + " (RD$" + mayorIngreso + ")");
    }
}