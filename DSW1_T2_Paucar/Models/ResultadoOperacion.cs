namespace DSW1_T2_Paucar.Models;
public sealed class ResultadoOperacion
{
    public bool Exito { get; init; }
    public string Mensaje { get; init; } = string.Empty;
    public static ResultadoOperacion Correcto(string mensaje) => new() { Exito = true, Mensaje = mensaje };
    public static ResultadoOperacion Fallido(string mensaje) => new() { Exito = false, Mensaje = mensaje };
}
