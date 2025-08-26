using MenuRN;
using System.Collections.Generic;
using System.Linq;

namespace MenuRN;

public class Alumno
{
    public string Nombre { get; private set; }
    public int Dni { get; private set; }
    public int? Nota { get; set; }
    public int? CodigoNacionalidad { get; set; }

    public Alumno(string nombre, int dni)
    {
        Nombre = nombre;
        Dni = dni;
        Nota = null;
        CodigoNacionalidad = null;
    }

    public void AsignarNota(int nota)
    {
        Nota = nota;
    }

    public void AsignarNacionalidad(int codigoNacionalidad)
    {
        CodigoNacionalidad = codigoNacionalidad;
    }

    public void ModificarNombre(string nuevoNombre)
    {
        Nombre = nuevoNombre;
    }

    public void ModificarNota(int nuevaNota)
    {
        Nota = nuevaNota;
    }

    public override string ToString()
    {
        string nacionalidad = CodigoNacionalidad.HasValue ? CodigoNacionalidad.Value.ToString() : "No asignada";
        int nota = Nota ?? 0;
        return $"Nombre: {Nombre}, DNI: {Dni}, Nota: {nota}, Codigo de Nacionalidad: {nacionalidad}(Si no sabe el significado del numero, consultarlo en la parte de paises Ty)";
    }
}
