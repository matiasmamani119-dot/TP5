using System;

struct Alumno
{
    public string Nombre;
    public double Nota1;
    public double Nota2;
    public double Nota3;
}

class Program
{
    static void MostrarPromedios(Alumno[] alumnos)
    {
        Console.WriteLine("\nPROMEDIOS DE LOS ALUMNOS");

        for (int i = 0; i < alumnos.Length; i++)
        {
            double promedio = (alumnos[i].Nota1 +
                               alumnos[i].Nota2 +
                               alumnos[i].Nota3) / 3;

            Console.WriteLine("Nombre: " + alumnos[i].Nombre +
                              " - Promedio: " + promedio.ToString("F2"));
        }
    }

    static void Main()
    {
        Alumno[] alumnos = new Alumno[10];

        for (int i = 0; i < alumnos.Length; i++)
        {
            Console.WriteLine("\nAlumno " + (i + 1));

            Console.Write("Nombre: ");
            alumnos[i].Nombre = Console.ReadLine();

            Console.Write("Nota 1: ");
            alumnos[i].Nota1 = double.Parse(Console.ReadLine());

            Console.Write("Nota 2: ");
            alumnos[i].Nota2 = double.Parse(Console.ReadLine());

            Console.Write("Nota 3: ");
            alumnos[i].Nota3 = double.Parse(Console.ReadLine());
        }

        MostrarPromedios(alumnos);

        Console.ReadKey();
    }
}