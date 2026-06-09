using System;

class Program
{
    static bool ValidarUsuario(string usuario)
    {
        foreach (char c in usuario)
        {
            if (!char.IsLetter(c))
            {
                return false;
            }
        }
        return true;
    }

    static bool ValidarContrasena(string contrasena)
    {
        bool tieneNumero = false;
        bool tieneMayuscula = false;
        bool tieneMinuscula = false;
        bool tieneEspecial = false;

        foreach (char c in contrasena)
        {
            if (char.IsDigit(c))
                tieneNumero = true;
            else if (char.IsUpper(c))
                tieneMayuscula = true;
            else if (char.IsLower(c))
                tieneMinuscula = true;
            else
                tieneEspecial = true;
        }

        return tieneNumero &&
               tieneMayuscula &&
               tieneMinuscula &&
               tieneEspecial;
    }

    static void Main()
    {
        string usuario;
        string contrasena;

        do
        {
            Console.Write("Ingrese nombre de usuario: ");
            usuario = Console.ReadLine();

            if (!ValidarUsuario(usuario))
            {
                Console.WriteLine("Error: el usuario solo puede contener letras.");
            }

        } while (!ValidarUsuario(usuario));

        do
        {
            Console.Write("Ingrese contraseña: ");
            contrasena = Console.ReadLine();

            if (!ValidarContrasena(contrasena))
            {
                Console.WriteLine("Error: la contraseña debe tener una mayúscula, una minúscula, un número y un carácter especial.");
            }

        } while (!ValidarContrasena(contrasena));

        Console.WriteLine("\nUsuario y contraseña válidos.");
        Console.ReadKey()
    }
}