using DSW1_T2_Paucar.Models;
using DSW1_T2_Paucar.Repository;
namespace DSW1_T2_Paucar.Services;
public class VehiculoService : IVehiculoService
{
    private readonly IVehiculoRepository _repository;
    public VehiculoService(IVehiculoRepository repository) => _repository = repository;
    public IEnumerable<Vehiculo> ListarVehiculos() => _repository.ListarVehiculos();
    public Vehiculo? ObtenerPorId(int id) => id > 0 ? _repository.ObtenerPorId(id) : null;
    public int RegistrarVehiculo(Vehiculo vehiculo) { Normalizar(vehiculo); return _repository.RegistrarVehiculo(vehiculo); }
    public bool ActualizarVehiculo(Vehiculo vehiculo) { Normalizar(vehiculo); return _repository.ActualizarVehiculo(vehiculo); }
    public bool EliminarVehiculo(int id) => id > 0 && _repository.EliminarVehiculo(id);
    public IEnumerable<Vehiculo> Buscar(string? marca, string? modelo) =>
        _repository.Buscar((marca ?? "").Trim(), (modelo ?? "").Trim());
    public ResultadoOperacion Reservar(int id)
    {
        var v = ObtenerPorId(id);
        if (v is null) return ResultadoOperacion.Fallido("No existe el vehículo solicitado.");
        if (v.Estado != EstadoVehiculo.Disponible) return ResultadoOperacion.Fallido("El vehículo no está Disponible y no puede reservarse.");
        return _repository.CambiarEstado(id, EstadoVehiculo.Disponible, EstadoVehiculo.Reservado)
            ? ResultadoOperacion.Correcto("Reserva realizada. El vehículo ahora está Reservado.")
            : ResultadoOperacion.Fallido("No se pudo reservar porque el estado cambió. Actualice la información.");
    }
    public ResultadoOperacion FinalizarReserva(int id)
    {
        var v = ObtenerPorId(id);
        if (v is null) return ResultadoOperacion.Fallido("No existe el vehículo solicitado.");
        if (v.Estado != EstadoVehiculo.Reservado) return ResultadoOperacion.Fallido("El vehículo no está Reservado y no se puede finalizar la reserva.");
        return _repository.CambiarEstado(id, EstadoVehiculo.Reservado, EstadoVehiculo.Disponible)
            ? ResultadoOperacion.Correcto("Reserva finalizada. El vehículo ahora está Disponible.")
            : ResultadoOperacion.Fallido("No se pudo finalizar porque el estado cambió. Actualice la información.");
    }
    private static void Normalizar(Vehiculo v)
    {
        v.Placa = (v.Placa ?? "").Trim().ToUpperInvariant();
        v.Marca = (v.Marca ?? "").Trim();
        v.Modelo = (v.Modelo ?? "").Trim();
    }
}
