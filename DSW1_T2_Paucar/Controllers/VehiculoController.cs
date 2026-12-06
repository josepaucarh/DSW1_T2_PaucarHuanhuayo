using DSW1_T2_Paucar.Models;
using DSW1_T2_Paucar.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace DSW1_T2_Paucar.Controllers;

public class VehiculoController : Controller
{
    private readonly IVehiculoService _service;
    private readonly ILogger<VehiculoController> _logger;

    public VehiculoController(IVehiculoService service, ILogger<VehiculoController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [NonAction]
    public IEnumerable<Vehiculo> ListarVehiculos() => _service.ListarVehiculos();

    public IActionResult Index()
    {
        ViewBag.Titulo = "Mantenimiento de vehículos";
        return View(ListarVehiculos());
    }

    [HttpGet]
    public IActionResult Crear()
    {
        CargarEstados();
        return View(new Vehiculo { Estado = EstadoVehiculo.Disponible, Anio = DateTime.Now.Year });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(Vehiculo vehiculo)
    {
        if (!ModelState.IsValid)
        {
            CargarEstados();
            return View(vehiculo);
        }

        try
        {
            _service.RegistrarVehiculo(vehiculo);
            TempData["Mensaje"] = "Vehículo registrado correctamente.";
            TempData["TipoMensaje"] = "success";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(Vehiculo.Placa), ex.Message);
            CargarEstados();
            return View(vehiculo);
        }
    }

    [HttpGet]
    public IActionResult Editar(int id)
    {
        var vehiculo = _service.ObtenerPorId(id);
        if (vehiculo is null)
        {
            TempData["Mensaje"] = "El vehículo solicitado no existe.";
            TempData["TipoMensaje"] = "warning";
            return RedirectToAction(nameof(Index));
        }
        CargarEstados();
        return View(vehiculo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(int id, Vehiculo vehiculo)
    {
        if (id != vehiculo.Id)
            return BadRequest("El identificador de la ruta no coincide con el vehículo enviado.");

        if (!ModelState.IsValid)
        {
            CargarEstados();
            return View(vehiculo);
        }

        try
        {
            if (!_service.ActualizarVehiculo(vehiculo))
            {
                TempData["Mensaje"] = "No se encontró el vehículo que intenta actualizar.";
                TempData["TipoMensaje"] = "warning";
            }
            else
            {
                TempData["Mensaje"] = "Vehículo actualizado correctamente.";
                TempData["TipoMensaje"] = "success";
            }
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(Vehiculo.Placa), ex.Message);
            CargarEstados();
            return View(vehiculo);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Eliminar(int id)
    {
        try
        {
            bool eliminado = _service.EliminarVehiculo(id);
            TempData["Mensaje"] = eliminado ? "Vehículo eliminado correctamente." : "No se encontró el vehículo.";
            TempData["TipoMensaje"] = eliminado ? "success" : "warning";
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            TempData["Mensaje"] = "No se puede eliminar el vehículo porque tiene registros relacionados. No se modificó ningún registro relacionado.";
            TempData["TipoMensaje"] = "warning";
            _logger.LogWarning(ex, "Intento de eliminar vehículo {VehiculoId} con registros relacionados.", id);
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Error SQL al eliminar el vehículo {VehiculoId}.", id);
            TempData["Mensaje"] = "Ocurrió un error al eliminar el vehículo. Inténtelo nuevamente.";
            TempData["TipoMensaje"] = "danger";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Buscar(string? marca, string? modelo)
    {
        ViewBag.Marca = marca ?? "";
        ViewBag.Modelo = modelo ?? "";
        return View(_service.Buscar(marca, modelo));
    }

    [HttpGet]
    public IActionResult Detalle(int id)
    {
        var vehiculo = _service.ObtenerPorId(id);
        if (vehiculo is null)
        {
            TempData["Mensaje"] = "El vehículo solicitado no existe.";
            TempData["TipoMensaje"] = "warning";
            return RedirectToAction(nameof(Buscar));
        }
        return View(vehiculo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Reservar(int id)
    {
        var resultado = _service.Reservar(id);
        TempData["Mensaje"] = resultado.Mensaje;
        TempData["TipoMensaje"] = resultado.Exito ? "success" : "warning";
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult FinalizarReserva(int id)
    {
        var resultado = _service.FinalizarReserva(id);
        TempData["Mensaje"] = resultado.Mensaje;
        TempData["TipoMensaje"] = resultado.Exito ? "success" : "warning";
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpGet]
    public IActionResult Error()
    {
        return View();
    }

    private void CargarEstados() => ViewBag.Estados = EstadoVehiculo.Todos;
}
