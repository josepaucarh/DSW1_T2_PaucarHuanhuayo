using DSW1_T2_Paucar.Models;
namespace DSW1_T2_Paucar.Services;
public interface IVehiculoService
{
    IEnumerable<Vehiculo> ListarVehiculos();
    Vehiculo? ObtenerPorId(int id);
    int RegistrarVehiculo(Vehiculo vehiculo);
    bool ActualizarVehiculo(Vehiculo vehiculo);
    bool EliminarVehiculo(int id);
    IEnumerable<Vehiculo> Buscar(string? marca, string? modelo);
    ResultadoOperacion Reservar(int id);
    ResultadoOperacion FinalizarReserva(int id);
}
