using System;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace MenuRN;

public class GestionAlumnos
{
    private List<Alumno> alumnos = new List<Alumno>();

    public int CantidadAprobados()
    {
        return alumnos.Count(a => a.Nota.HasValue && a.Nota.Value >= 4);
    }

    public bool CargarAlumno(string nombre, int dni)
    {
        if (alumnos.Any(a => a.Dni == dni))
        {
            MostrarError("Ya existe un alumno con ese DNI.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(nombre) || !nombre.All(char.IsLetter))
        {
            MostrarError("El nombre del alumno no puede estar vacío.");
            return false;
        }

        if (dni <= 0 || dni < 1000000 || dni > 99999999)
        {
            MostrarError("El DNI debe ser un número válido entre 1000000 y 99999999.");
            return false;
        }
        nombre = FormatearNombre(nombre);
        alumnos.Add(new Alumno (nombre, dni));
        return true;
    }

    public bool AsignarNota(int dni, int nota)
    {
        if (nota < 1 || nota > 10)
        {
            MostrarError("La nota debe estar entre 1 y 10.");
            return false;
        }

        Alumno alumno = alumnos.FirstOrDefault(a => a.Dni == dni);
        if (alumno != null)
        {
            if (alumno.Nota.HasValue)
            {
                MostrarError("ya tiene una nota asignada.");
                return false;
            }

            alumno.AsignarNota(nota);
            return true;
        }

        else
        {
            MostrarError("No se encontró un alumno con ese DNI.");
            return false;
        }
    }

    public bool ModificarNombre(int dni, string nuevoNombre)
    {
        if (string.IsNullOrWhiteSpace(nuevoNombre) || !nuevoNombre.All(char.IsLetter))
        {
            MostrarError("El nombre del alumno no puede estar vacío y solo puede contener letras.");
            return false;
        }

        nuevoNombre = FormatearNombre(nuevoNombre);
        Alumno alumno = alumnos.FirstOrDefault(a => a.Dni == dni);
        if (alumno != null)
        {
            alumno.ModificarNombre(nuevoNombre);
            return true;
        }
        else
        {
            MostrarError("No se encontró un alumno con ese DNI.");
            return false;
        }
    }

    public bool ModificarNota(int dni, int nuevaNota)
    {
        if (nuevaNota < 1 || nuevaNota > 10)
        {
            MostrarError("La nota debe estar entre 1 y 10.");
            return false;
        }

        Alumno alumno = alumnos.FirstOrDefault(a => a.Dni == dni);
        if (alumno != null)
        {
            alumno.ModificarNota(nuevaNota);
            return true;
        }
        else
        {
            MostrarError("No se encontró un alumno con ese DNI.");
            return false;
        }
    }

    public Alumno ConsultarAlumno(int dni)
    {
        Alumno alumno = alumnos.FirstOrDefault(a => a.Dni == dni);
        if (alumno == null)
        {
            MostrarError("No se encontró un alumno con ese DNI.");
        }
        return alumno;
    }

    public double PromedioNotas()
    {
        if (alumnos.Count == 0)
        {
            MostrarError("No hay alumnos registrados.");
            return 0;
        }

        double sumaNotas = 0;
        int contador = 0;
        foreach (var alumno in alumnos)
        {
            if (alumno.Nota.HasValue)
            {
                sumaNotas += alumno.Nota.Value;
                contador++;
            }
        }

        if (contador == 0)
        {
            MostrarError("No hay notas asignadas a los alumnos.");
            return 0;
        }
        return sumaNotas / contador;
    }

    public bool BajaAlumno(int dni)
    {
        Alumno alumno = alumnos.FirstOrDefault(a => a.Dni == dni);
        if (alumno != null)
        {
            alumnos.Remove(alumno);
            return true;
        }
        else
        {
            MostrarError("No se encontró un alumno con ese DNI.");
            return false;
        }
    }

    /* public bool AsignarNacionalidad(int dni, int codigoNacionalidad)
     {
         Alumno alumno = alumnos.FirstOrDefault(a => a.Dni == dni);
         if (alumno != null)
         {
             alumno.AsignarNacionalidad(codigoNacionalidad);
             return true;
         }
         else
         {
             MostrarError("No se encontró un alumno con ese DNI.");
             return false;
         }
     }*/
     private static string FormatearNombre(string nombre)
     {
         if (string.IsNullOrEmpty(nombre))
         {
             return nombre;
         }
         return char.ToUpper(nombre[0]) + nombre.Substring(1).ToLower();
     }
    public bool AsignarNacionalidad(int dni, int codigoNacionalidad)
    {
        Alumno alumno = alumnos.FirstOrDefault(a => a.Dni == dni);
        if (alumno == null)
        {
            MostrarError("No se encontró un alumno con ese DNI.");
            return false;
        }
        if (alumno.CodigoNacionalidad != null)
        {
            MostrarError("El alumno ya tiene una nacionalidad asignada.");
            return false;
        }
        alumno.AsignarNacionalidad(codigoNacionalidad);
        return true;
    }

    private static void MostrarError(string mensaje)
    {
        Console.WriteLine($"Error: {mensaje}");
    }
}