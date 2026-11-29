using System;

class Program
{
    static void Main()
    {
        // Solicitar un número entero al usuario
        Console.Write("Digite un número: ");
        int numero = int.Parse(Console.ReadLine());

        Console.WriteLine();
        Console.WriteLine("Tabla del " + numero);

        // Ciclo for para mostrar la tabla desde el 1 hasta el 12
        for (int i = 1; i <= 12; i++)
        {
            int resultado = numero * i;
            Console.WriteLine(numero + " x " + i + " = " + resultado);
        }
    }
}