using System;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace MenuRN;

public class GestionPaises
{
    private List<Pais> paises = new List<Pais>();

    public bool CargarPais(string nombrePais, int codigoInternacional )
    {
        if (paises.Any(p => p.CodigoInternacional == codigoInternacional))
        {
            MostrarError("Ya existe un país con ese código internacional.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(nombrePais) || !nombrePais.All(char.IsLetter))
        {
            MostrarError("El nombre del país no puede contener números o caracteres especiales.");
            return false;
        }

        if (codigoInternacional <= 0 || codigoInternacional > 999)
        {
            MostrarError("El código internacional debe ser un número válido entre 1 y 999.");
            return false;
        }

        nombrePais = FormatearNombre(nombrePais);
        paises.Add(new Pais(codigoInternacional, nombrePais));
        return true;
    }

    public bool ModificarPais(int codigoInternacional, string nuevoNombrePais)
    {
        if (string.IsNullOrWhiteSpace(nuevoNombrePais) || !nuevoNombrePais.All(char.IsLetter))
        {
            MostrarError("El nuevo nombre del país no puede estar vacío o contener números.");
            return false;
        }

        nuevoNombrePais = FormatearNombre(nuevoNombrePais);
        Pais pais = paises.FirstOrDefault(p => p.CodigoInternacional == codigoInternacional);
        if (pais != null)
        {
            pais.ModificarPais(nuevoNombrePais);
            return true;
        }
        else
        {
            MostrarError("No se encontró un país con ese código internacional.");
            return false;
        }
    }

    public Pais ConsultarPais(int codigoInternacional)
    {
        if (codigoInternacional <= 0 || codigoInternacional > 999)
        {
            MostrarError("El código internacional debe ser un número válido entre 1 y 999.");
            return null;
        }
        Pais pais = paises.FirstOrDefault(p => p.CodigoInternacional == codigoInternacional);
        if (pais == null)
        {
            MostrarError("No se encontró un país con ese código internacional.");
        }
        return pais;
    }

    public bool BajaPais(int codigoInternacional)
    {
        Pais pais = paises.FirstOrDefault(p => p.CodigoInternacional == codigoInternacional);
        if (pais != null)
        {
            paises.Remove(pais);
            return true;
        }
        else
        {
            MostrarError("No se encontró un país con ese código internacional.");
            return false;
        }
    }

    /*public bool AsignarNacionalidadCodigo(string nombrePais, int codigo)
{
    Pais pais = paises.FirstOrDefault(p => p.NombrePais == nombrePais);
    if (pais != null)
    {
        pais.CodigoInternacional = codigo;
        return true;
    }
    else
    {
        MostrarError($"No se encontró el país con nombre '{nombrePais}'.");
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

    private static void MostrarError(string mensaje)
    {
        Console.WriteLine($"Error: {mensaje}");
    }
}
