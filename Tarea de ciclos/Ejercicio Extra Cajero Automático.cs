using System;

class Program
{
    static void Main()
    {
        int cantidadDepositos = 0;

        // Validar que la cantidad de depósitos sea mayor a 0
        while (cantidadDepositos <= 0)
        {
            Console.Write("¿Cuántos depósitos realizará?: ");
            cantidadDepositos = int.Parse(Console.ReadLine());

            if (cantidadDepositos <= 0)
            {
                Console.WriteLine("Error: Debe realizar al menos un depósito.");
            }
        }

        Console.WriteLine();

        double balance = 0;

        // Ciclo for para solicitar el monto de cada depósito
        for (int i = 1; i <= cantidadDepositos; i++)
        {
            double monto = 0;

            // Validar que el monto del depósito sea positivo
            while (monto <= 0)
            {
                Console.Write("Depósito " + i + ": ");
                monto = double.Parse(Console.ReadLine());

                if (monto <= 0)
                {
                    Console.WriteLine("Error: El monto del depósito debe ser mayor que 0.");
                }
            }

            // Acumular el depósito al balance final
            balance = balance + monto;
        }

        Console.WriteLine();
        Console.WriteLine("Balance acumulado: RD$" + balance);
    }
}