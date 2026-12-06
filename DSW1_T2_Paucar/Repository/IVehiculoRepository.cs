using DSW1_T2_Paucar.Models;

namespace DSW1_T2_Paucar.Repository;

public interface IVehiculoRepository
{
    IEnumerable<Vehiculo> ListarVehiculos();
    Vehiculo? ObtenerPorId(int id);
    int RegistrarVehiculo(Vehiculo vehiculo);
    bool ActualizarVehiculo(Vehiculo vehiculo);
    bool EliminarVehiculo(int id);
    IEnumerable<Vehiculo> Buscar(string marca, string modelo);
    bool CambiarEstado(int id, string estadoEsperado, string nuevoEstado);
}
