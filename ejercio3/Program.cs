using System;
using System.Collections.Generic;

namespace YAGNIExample
{
    class Program
    {
        static List<Product> productos = new List<Product>();
        static int idCounter = 1;

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n1. Agregar producto");
                Console.WriteLine("2. Eliminar producto");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                if (opcion == "1") AgregarProducto();
                else if (opcion == "2") EliminarProducto();
                else if (opcion == "3") break;
            }
        }

        static void AgregarProducto()
        {
            Console.Write("Ingrese el nombre del producto: ");
            string nombre = Console.ReadLine();
            Console.Write("Ingrese el precio: ");
            double precio = double.Parse(Console.ReadLine());

            productos.Add(new Product { Id = idCounter++, Nombre = nombre, Precio = precio });
            Console.WriteLine($"Producto '{nombre}' agregado con éxito.");
        }

        static void EliminarProducto()
        {
            Console.Write("Ingrese el ID del producto a eliminar: ");
            int id = int.Parse(Console.ReadLine());
            var producto = productos.Find(p => p.Id == id);
            if (producto != null)
            {
                productos.Remove(producto);
                Console.WriteLine("Producto eliminado con éxito.");
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }
        }
    }

    class Product
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }
    }
}