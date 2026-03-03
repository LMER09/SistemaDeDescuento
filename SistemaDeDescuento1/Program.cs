using System;

namespace SistemaDeDescuento
{
    class Program
    {
        static void Main(string[] args)
        {
            //Declarar variables
            int Estudiante, edad;
            double compra, descuento, totalDeCompra;

            Console.WriteLine("¿Usted es estudiante? (Si=1/No=0)");
            Estudiante = int.Parse(Console.ReadLine());

            Console.WriteLine("¿Cual es su edad?");
            edad = int.Parse(Console.ReadLine());

            Console.WriteLine("¿Cual es el valor de su compra?");
            compra = double.Parse(Console.ReadLine());

            descuento = compra * 0.20;
            totalDeCompra = compra - descuento;

            if (edad >= 65 || compra > 1000 || Estudiante == 1)
            {
                Console.WriteLine("Usted aplica para un 20% de descuento. Su total a pagar es de " + totalDeCompra);
            }
            else
            {
                Console.WriteLine("Usted no aplica para el 20% de descuento. Gracias por su compra.");
            }
            Console.ReadKey();
        }
    }
}
