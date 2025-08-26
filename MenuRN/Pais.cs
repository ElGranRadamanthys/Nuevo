namespace MenuRN;

public class Pais
{
    public int? CodigoInternacional { get; set; }
    public string NombrePais { get; set; }

    public Pais(int codigoInternacional, string nombrePais)
    {
        CodigoInternacional = codigoInternacional;
        NombrePais = nombrePais;
    }

    public void ModificarPais(string nuevoNombrePais)
    {
        NombrePais = nuevoNombrePais;
    }

    public override string ToString()
    {
        return $"Codigo Internacional: {CodigoInternacional}, Nombre del Pais: {NombrePais}";
    }
}