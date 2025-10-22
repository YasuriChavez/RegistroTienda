using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroTienda
{
    internal class Program
    {
        static double ObtenerDescuento(double montoTotal)
        {
            double valorDescuento;

            if (montoTotal >= 500)
                valorDescuento = montoTotal * 0.10;
            else if (montoTotal >= 200)
                valorDescuento = montoTotal * 0.05;
            else
                valorDescuento = 0;

            return valorDescuento;
        }
        static double SolesADolares(double montoSoles)
        {
            const double tipoCambio = 3.50;
            return montoSoles / tipoCambio;
        }
        static void Main(string[] args)
        {
            string articulo, masVendido = "", masCaro = "";
            int cantIngresada, cantMax = 0;
            double precioUnitario, sumaTotal = 0, precioMayor = 0;
            string opcion = "S";

            while (opcion == "S" || opcion == "s")
            {
                Console.WriteLine("Ingrese el nombre del producto:");
                articulo = Console.ReadLine();

                Console.WriteLine("Ingrese la cantidad:");
                cantIngresada = int.Parse(Console.ReadLine());

                Console.WriteLine("Ingrese el precio unitario (S/):");
                precioUnitario = double.Parse(Console.ReadLine());

                double importe = cantIngresada * precioUnitario;
                sumaTotal = sumaTotal + importe;

                if (cantIngresada > cantMax)
                {
                    cantMax = cantIngresada;
                    masVendido = articulo;
                }

                if (precioUnitario > precioMayor)
                {
                    precioMayor = precioUnitario;
                    masCaro = articulo;
                }

                Console.WriteLine("¿Desea registrar otro producto? (S/N):");
                opcion = Console.ReadLine();
                Console.WriteLine();
            }

            double descuentoAplicado = ObtenerDescuento(sumaTotal);
            double totalConDescuento = sumaTotal - descuentoAplicado;
            double totalEnDolares = SolesADolares(totalConDescuento);

            Console.WriteLine(" ---------- RESUMEN DE COMPRA -----------");
            Console.WriteLine("Total antes del descuento: S/ " + sumaTotal);
            Console.WriteLine("Descuento aplicado: S/ " + descuentoAplicado);
            Console.WriteLine("Total después del descuento: S/ " + totalConDescuento);
            Console.WriteLine("Total en dólares: $ " + totalEnDolares);
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Producto más vendido: " + masVendido);
            Console.WriteLine("Producto más caro: " + masCaro);
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Gracias por comprar :)");

            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadLine();
        }
    }
}
