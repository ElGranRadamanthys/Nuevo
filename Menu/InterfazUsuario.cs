using System;
using System.Runtime.CompilerServices;
using MenuRN;

namespace Menu
{
    public static class InterfazUsuario
    {
        
        private static GestionAlumnos gestionAlumnos = new GestionAlumnos();
        private static GestionPaises gestionPaises = new GestionPaises();
        public static void MenuPaises()
        {

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Menu de Paises");
                Console.WriteLine("1. Agregar Pais");
                Console.WriteLine("2. Modificar Pais");
                Console.WriteLine("3. Baja de Pais");
                Console.WriteLine("4. Consultar Paises");
                Console.WriteLine("5. Asignar Nacionalidad a Alumno");
                Console.WriteLine("6. Modificar Nacionalidad de Alumno");
                Console.WriteLine("7. Volver al Menu Principal");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Clear();
                        CargarPais();
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        break;
                    case "2":
                        Console.Clear();
                        ModificarPais();
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.Clear();
                        BajaPais();
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        break;
                    case "4":
                        Console.Clear();
                        ConsultarPaises();
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        break;
                    case "5":
                        Console.Clear();
                        AsignarNacionalidadCodigo(gestionAlumnos, gestionPaises);
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        break;
                    case "6":
                        Console.Clear();
                        ModificarPaisAlumno(gestionAlumnos, gestionPaises);
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        break;
                    case "7":
                        Console.Clear();
                        return;
                    default:
                        Console.Clear();
                        Console.WriteLine("Opción no válida, por favor intente de nuevo.");
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        break;
                }
            }
        }
        public static void MenuAlumnos()
        {
            //GestionAlumnos gestionAlumnos = new GestionAlumnos();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Menu de Alumnos");
                Console.WriteLine("1. Agregar Alumno");
                Console.WriteLine("2. Modificar Alumno");
                Console.WriteLine("3. Baja de Alumno");
                Console.WriteLine("4. Consultar Alumnos");
                Console.WriteLine("5. Asignar Nota a Alumno");
                Console.WriteLine("6. Modificar Nota de Alumno");
                Console.WriteLine("7. Consultar cantidad de aprobados");
                Console.WriteLine("8. Calcular Promedio de Notas");
                Console.WriteLine("9. Volver al Menu Principal");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Clear();
                        CargarAlumno();
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        break;
                    case "2":
                        Console.Clear();
                        ModificarAlumno();
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.Clear();
                        BajaAlumno();
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        break;
                    case "4":
                        Console.Clear();
                        ConsultarAlumnos();
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        break;
                    case "5":
                        Console.Clear();
                        AsignarNota();
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        break;
                    case "6":
                        Console.Clear();
                        ModificarNota();
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        break;
                    case "7":
                        Console.Clear();
                        CantidadAprobados(gestionAlumnos);
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        break;
                    case "8":
                        Console.Clear();
                        CalcularPromedio();
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        break;
                    case "9":
                        Console.Clear();
                        return;
                    default:
                        Console.Clear();
                        Console.WriteLine("Opción no válida, por favor intente de nuevo.");
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        break;
                }
            }
        }

        public static void CargarPais()
        {
            Console.Write("Ingrese el nombre del país: ");
            string pais = Console.ReadLine();
            Console.Write("Ingrese el código internacional del país: ");
            //GestionPaises gestion = new GestionPaises();
            if (int.TryParse(Console.ReadLine(), out int codigoInternacional))
            {
                if (!gestionPaises.CargarPais(pais, codigoInternacional))
                {
                    // el error ya se muestra en el metodo CargarPais de gestionpaises con el MostrarError
                }
                else
                {
                    Console.WriteLine($"País '{pais}' con código internacional {codigoInternacional} cargado exitosamente.");
                }
            }
            else
            {
                Console.WriteLine("El código internacional debe ser un número válido.");
            }
        }

        public static void ModificarPais()
        {
            Console.Write("ingrese el codigo internacionaldel pais a modificar: ");
            if (int.TryParse(Console.ReadLine(), out int codigoInternacional))
            {
                Console.Write("Ingrese el nuevo nombre del país: ");
                string nuevoNombrePais = Console.ReadLine();
                //GestionPaises gestion = new GestionPaises();
                if (!gestionPaises.ModificarPais(codigoInternacional, nuevoNombrePais))
                {
                    // lo mismo que aclare arriba
                }
                else
                {
                    Console.WriteLine($"País con código internacional {codigoInternacional} modificado exitosamente a '{nuevoNombrePais}'.");
                }
            }
            else
            {
                Console.WriteLine("El código internacional no es válido.");
            }
        }

        public static void ModificarPaisAlumno(GestionAlumnos gestionAlumnos, GestionPaises gestionPaises)
        {
            Console.Write("Ingrese el DNI del alumno: ");
            if (int.TryParse(Console.ReadLine(), out int dni))
            {
                Alumno alumno = gestionAlumnos.ConsultarAlumno(dni);

                if (alumno == null)
                {
                    Console.WriteLine("No se encontró un alumno con ese DNI.");
                    return;
                }
                Console.Write("Ingrese el nuevo código internacional del país: ");
                if (int.TryParse(Console.ReadLine(), out int nuevoCodigo))
                {
                    Pais pais = gestionPaises.ConsultarPais(nuevoCodigo);
                    if (pais == null)
                    {
                        Console.WriteLine("No se encontró un país con ese código internacional.");
                        return;
                    }
                    alumno.AsignarNacionalidad(nuevoCodigo);
                    Console.WriteLine($"Nacionalidad '{pais.NombrePais}' asignada al alumno con DNI {dni}.");
                }
                else
                {
                    Console.WriteLine("El código internacional no valido.");
                }
            }
            else
            {
                Console.WriteLine("El DNI debe ser un número válido.");
            }
        }

        public static void BajaPais()
        {
            Console.Write("Ingrese el codigo internacional del pais a dar de baja: ");
            if (int.TryParse(Console.ReadLine(), out int codigoInternacional))
            {
                //GestionPaises gestion = new GestionPaises();
                if (!gestionPaises.BajaPais(codigoInternacional))
                {
                    // lo mismo que aclare arriba
                }
                else
                {
                    Console.WriteLine($"País con código internacional {codigoInternacional} dado de baja exitosamente.");
                }
            }
            else
            {
                Console.WriteLine("El código internacional no es válido.");
            }
        }

        /*public static void ConsultarPaises()
        {
            Console.Write("Ingrese el código internacional del país a consultar: ");
            if (int.TryParse(Console.ReadLine(), out int codigoInternacional))
            {
                //GestionPaises gestion = new GestionPaises();
                Pais pais = gestionPaises.ConsultarPais(codigoInternacional);
                if (pais != null)
                {
                    Console.WriteLine(pais);
                }
                else
                {
                    Console.WriteLine("No se encontró un país con ese código internacional.");
                }
            }
        }*/
        public static void ConsultarPaises()
        {
            Console.Write("Ingrese el código internacional del país a consultar: ");
            string inputCodigo = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(inputCodigo))
            {
                Console.WriteLine("El código internacional no puede estar vacío.");
                return;
            }
            if (!int.TryParse(inputCodigo, out int codigoInternacional))
            {
                Console.WriteLine("El código internacional debe ser un número válido.");
                return;
            }
            Pais pais = gestionPaises.ConsultarPais(codigoInternacional);
            if (pais != null)
            {
                Console.WriteLine(pais);
            }
            else
            {
                Console.WriteLine("No se encontró un país con ese código internacional.");
            }
        }

         public static void AsignarNacionalidadCodigo(GestionAlumnos gestionAlumnos, GestionPaises gestionPaises)
         {
             Console.Write("Ingrese el DNI del alumno: ");
             if (int.TryParse(Console.ReadLine(), out int dni))
             {
                 Console.Write("Ingrese el código internacional del país: ");
                 if (int.TryParse(Console.ReadLine(), out int codigoInternacional))
                 {
                     Pais pais = gestionPaises.ConsultarPais(codigoInternacional);
                     if (pais != null)
                     {
                         bool exitoRey = gestionAlumnos.AsignarNacionalidad(dni, codigoInternacional);

                         if (exitoRey)
                         {
                             Console.WriteLine($"Nacionalidad '{pais.NombrePais}' asignada al alumno con DNI {dni}.");
                         }
                     }
                 }
             }
             else
             {
                 Console.WriteLine("El DNI debe ser un número válido.");
             }
         }
        

        public static void CargarAlumno()
        {
            Console.Write("Ingrese el nombre del alumno: ");
            string nombre = Console.ReadLine();
            Console.Write("Ingrese el DNI del alumno: ");
            //int dni = int.Parse(Console.ReadLine());
            //GestionAlumnos gestion = new GestionAlumnos();
            if (int.TryParse(Console.ReadLine(), out int dni))
            {
                if (!gestionAlumnos.CargarAlumno(nombre, dni))
                {
                    // lo mismo que dije antes
                }
                else
                {
                    Console.WriteLine($"Alumno '{nombre}' con DNI {dni} cargado exitosamente.");
                }
            }
            else
            {
                Console.WriteLine("El DNI debe ser un número válido entre 1000000 y 99999999.");
            }
        }

        public static void ModificarAlumno()
        {
            Console.Write("Ingrese el DNI del alumno: ");
            if (int.TryParse(Console.ReadLine(), out int dni))
            {
                Console.Write("Ingrese el nuevo nombre del alumno: ");
                string nuevoNombre = Console.ReadLine();
                if (!gestionAlumnos.ModificarNombre(dni, nuevoNombre))
                {
                    // lo mismo que dije antes
                }
                else
                {
                    Console.WriteLine($"Nombre del alumno con DNI {dni} modificado exitosamente a '{nuevoNombre}'.");
                }
            }
            else
            {
                Console.WriteLine("El DNI debe ser un número válido.");
            }
        }

        /*public static void BajaAlumno()
        {
            Console.Write("Ingrese el DNI del alumno a dar de baja: ");
            int dni = int.Parse(Console.ReadLine());
            // GestionAlumnos gestion = new GestionAlumnos();
            if (!gestionAlumnos.BajaAlumno(dni))
            {
                // lo mismo que dije antes
            }
            else
            {
                Console.WriteLine($"Alumno con DNI {dni} dado de baja exitosamente.");
            }
        }*/
        public static void BajaAlumno()
        {
            Console.Write("Ingrese el DNI del alumno a dar de baja: ");
            if (int.TryParse(Console.ReadLine(), out int dni))
            {
                if (!gestionAlumnos.BajaAlumno(dni))
                {
                    // lo mismo que dije antes
                }
                else
                {
                    Console.WriteLine($"Alumno con DNI {dni} dado de baja exitosamente.");
                }
            }
            else
            {
                Console.WriteLine("El DNI debe ser un número válido.");
            }
        }

        public static void ConsultarAlumnos()
        {
            Console.Write("Ingrese el DNI del alumno a consultar: ");
            string inputDni = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(inputDni))
            {
                Console.WriteLine("El DNI no puede estar vacío.");
                return;
            }
            if (!int.TryParse(inputDni, out int dni))
            {
                Console.WriteLine("El DNI debe ser un número válido.");
                return;
            }
            Alumno alumno = gestionAlumnos.ConsultarAlumno(dni);
            if (alumno != null)
            {
                Console.WriteLine(alumno);
            }
            
        }

        /*public static void AsignarNota()
        {
            Console.Write("Ingrese el DNI del alumno: ");
            int dni = int.Parse(Console.ReadLine());
            Console.Write("Ingrese la nota del alumno: ");
            //  GestionAlumnos gestion = new GestionAlumnos();
            if (int.TryParse(Console.ReadLine(), out int nota))
            {
                if (!gestionAlumnos.AsignarNota(dni, nota))
                {
                    // lo mismo que dije antes
                }
                else
                {
                    Console.WriteLine($"Nota {nota} asignada al alumno con DNI {dni}.");
                }
            }
            else
            {
                Console.WriteLine("La nota debe ser un número válido entre 1 y 10.");
            }
        }*/
        public static void AsignarNota()
        {
            Console.Write("Ingrese el DNI del alumno: ");
            string inputDni = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(inputDni))
            {
                Console.WriteLine("El DNI no puede estar vacío.");
                return;
            }

            if (!int.TryParse(inputDni, out int dni))
            {
                Console.WriteLine("El DNI debe ser un número válido.");
                return;
            }

            Console.Write("Ingrese la nota del alumno: ");
            string inputNota = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(inputNota))
            {
                Console.WriteLine("La nota no puede estar vacía.");
                return;
            }

            if (int.TryParse(inputNota, out int nota))
            {
                if (!gestionAlumnos.AsignarNota(dni, nota))
                {
                    // lo mismo que dije antes
                }
                else
                {
                    Console.WriteLine($"Nota {nota} asignada al alumno con DNI {dni}.");
                }
            }
            else
            {
                Console.WriteLine("La nota debe ser un número válido entre 1 y 10.");
            }
        }

        public static void ModificarNota()
        {
            Console.Write("Ingrese el DNI del alumno: ");
            string inputDni = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(inputDni))
            {
                Console.WriteLine("El DNI no puede estar vacío.");
                return;
            }
            if (!int.TryParse(inputDni, out int dni))
            {
                Console.WriteLine("El DNI debe ser un número válido.");
                return;
            }
            Console.Write("Ingrese la nueva nota del alumno: ");
            string inputNota = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(inputNota))
            {
                Console.WriteLine("La nota no puede estar vacía.");
                return;
            }
            if (!int.TryParse(inputNota, out int nuevaNota))
            {
                Console.WriteLine("La nota debe ser un número válido.");
                return;
            }
            if (nuevaNota < 1 || nuevaNota > 10)
            {
                Console.WriteLine("La nota debe estar entre 1 y 10.");
                return;
            }
            if (!gestionAlumnos.ModificarNota(dni, nuevaNota))
            {
                // lo mismo que dije antes
            }
            else
            {
                Console.WriteLine($"Nota del alumno con DNI {dni} modificada exitosamente a {nuevaNota}.");
            }
        }

        public static void CantidadAprobados(GestionAlumnos gestionAlumnos)
        {
            int aprobados = gestionAlumnos.CantidadAprobados();
            Console.WriteLine($"Cantidad de alumnos aprobados: {aprobados}");
        }

        public static void CalcularPromedio()
        {
           // GestionAlumnos gestionAlumnos = new GestionAlumnos();
            double promedio = gestionAlumnos.PromedioNotas();
            if (promedio == 0)
            {
                // ya se muestra
            }
            else
            {
                Console.WriteLine($"El promedio de las notas es: {promedio}");
            }
        }
    }
}