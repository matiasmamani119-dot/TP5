using System;

class Program
{
    static double CalcularPrecioVenta(double precioCompra, double margenGanancia)
    {
        return precioCompra + (precioCompra * margenGanancia / 100);
    }

    static void Main()
    {
        double precioCompra, margenGanancia;

        Console.Write("Ingrese el precio de compra: ");
        precioCompra = double.Parse(Console.ReadLine());

        Console.Write("Ingrese el margen de ganancia (%): ");
        margenGanancia = double.Parse(Console.ReadLine());

        double precioVenta = CalcularPrecioVenta(precioCompra, margenGanancia);

        Console.WriteLine("Precio de venta: $" + precioVenta);
    }
}