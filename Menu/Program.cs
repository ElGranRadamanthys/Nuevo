using System;
using MenuRN;

namespace Menu;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Menu Principal");
            Console.WriteLine("Seleccione una opción: ");
            Console.WriteLine("1. Gestionar Alumnos");
            Console.WriteLine("2. Gestionar Paises");
            Console.WriteLine("3. Salir");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.Clear();
                    InterfazUsuario.MenuAlumnos();
                    break;
                case "2":
                    Console.Clear();
                    InterfazUsuario.MenuPaises();
                    break;
                case "3":
                    Console.Clear();
                    Console.WriteLine("Saliendo, gracias por utilizarnos");
                    return;
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Opción no válida, por favor intente de nuevo.");
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        }
    }
}
