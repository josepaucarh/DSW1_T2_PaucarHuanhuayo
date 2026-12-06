namespace DSW1_T2_Paucar.Models;
public static class EstadoVehiculo
{
    public const string Disponible = "Disponible";
    public const string Reservado = "Reservado";
    public const string Mantenimiento = "Mantenimiento";
    public static readonly string[] Todos = { Disponible, Reservado, Mantenimiento };
}
