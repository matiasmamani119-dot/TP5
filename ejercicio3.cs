using System;

class Program
{
    static double CalcularMontoFinal(double montoCompra, string dia)
    {
        dia = dia.ToLower();

        if ((dia == "lunes" || dia == "martes" || dia == "miercoles") && montoCompra > 150000)
        {
            return montoCompra * 0.70; // 30% de descuento
        }
        else if ((dia == "jueves" || dia == "viernes") && montoCompra > 200000)
        {
            return montoCompra * 0.85; // 15% de descuento
        }
        else if (dia == "sabado" || dia == "domingo")
        {
            return montoCompra * 0.90; // 10% de descuento
        }
        else
        {
            return montoCompra; // Sin descuento
        }
    }

    static void Main()
    {
        double monto;
        string dia;

        Console.Write("Ingrese el monto de la compra: ");
        monto = double.Parse(Console.ReadLine());

        Console.Write("Ingrese el día de la compra: ");
        dia = Console.ReadLine();

        double montoFinal = CalcularMontoFinal(monto, dia);

        Console.WriteLine("Monto a pagar: $" + montoFinal);

        Console.ReadKey();
    }
}