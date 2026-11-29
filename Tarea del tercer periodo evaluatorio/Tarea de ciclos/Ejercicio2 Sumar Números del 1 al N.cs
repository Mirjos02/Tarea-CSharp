using System;

class Program
{
    static void Main()
    {
        int n = 0;

        // Validar que el número ingresado sea positivo
        while (n <= 0)
        {
            Console.Write("Digite un número: ");
            n = int.Parse(Console.ReadLine());

            if (n <= 0)
            {
                Console.WriteLine("Error: Debe digitar un número positivo mayor que 0.");
            }
        }

        int suma = 0;

        // Ciclo for para sumar todos los números desde 1 hasta N
        for (int i = 1; i <= n; i++)
        {
            suma = suma + i;
        }

        Console.WriteLine();
        Console.WriteLine("Resultado: " + suma);
        Console.WriteLine("Porque:");

        // Ciclo for para mostrar los pasos de la suma
        for (int i = 1; i <= n; i++)
        {
            Console.Write(i);

            if (i < n)
            {
                Console.Write(" + ");
            }
            else
            {
                Console.WriteLine(" = " + suma);
            }
        }
    }
}