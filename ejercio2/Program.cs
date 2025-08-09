using System;

namespace DRYExample
{
    class Program
    {
        static void Main()
        {
            Console.Write("Seleccione el tipo de empleado (1: Tiempo completo, 2: Medio tiempo): ");
            int tipo = int.Parse(Console.ReadLine());

            double salarioBruto;
            if (tipo == 1)
            {
                Console.Write("Ingrese el salario base: ");
                salarioBruto = double.Parse(Console.ReadLine());
            }
            else
            {
                Console.Write("Ingrese el sueldo por hora: ");
                double sueldoHora = double.Parse(Console.ReadLine());
                Console.Write("Ingrese las horas trabajadas: ");
                double horas = double.Parse(Console.ReadLine());
                salarioBruto = sueldoHora * horas;
            }

            double salarioNeto = CalcularSalarioNeto(salarioBruto);
            Console.WriteLine($"Salario neto después de impuestos y bono: {salarioNeto:F2}");
        }

        static double CalcularSalarioNeto(double salarioBruto)
        {
            double impuestos = salarioBruto * 0.18;
            double bono = salarioBruto * 0.05;
            return salarioBruto - impuestos + bono;
        }
    }
}