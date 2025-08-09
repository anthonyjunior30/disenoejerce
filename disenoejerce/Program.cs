using System;
using System.Linq;

namespace KISSExample
{
    class Program
    {
        static void Main()
        {
            Console.Write("Ingrese los precios de los platos (separados por comas): ");
            double[] precios = Console.ReadLine()
                                       .Split(',')
                                       .Select(p => double.Parse(p.Trim()))
                                       .ToArray();

            Console.Write("¿Desea agregar una propina personalizada? (s/n): ");
            string respuesta = Console.ReadLine().Trim().ToLower();

            double propina = 0.10; // 10% por defecto
            if (respuesta == "s")
            {
                Console.Write("Ingrese el porcentaje de propina: ");
                propina = double.Parse(Console.ReadLine()) / 100;
            }

            double total = precios.Sum() * (1 + propina);
            Console.WriteLine($"Total a pagar: {total:F2}");
        }
    }
}
