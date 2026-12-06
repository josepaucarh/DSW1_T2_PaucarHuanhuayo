using System.ComponentModel.DataAnnotations;
namespace DSW1_T2_Paucar.Models;
public class Vehiculo
{
    public int Id { get; set; }
    [Required(ErrorMessage = "La placa es obligatoria.")]
    [StringLength(10, ErrorMessage = "La placa admite máximo 10 caracteres.")]
    public string Placa { get; set; } = string.Empty;
    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(60, ErrorMessage = "La marca admite máximo 60 caracteres.")]
    public string Marca { get; set; } = string.Empty;
    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [StringLength(60, ErrorMessage = "El modelo admite máximo 60 caracteres.")]
    public string Modelo { get; set; } = string.Empty;
    [AnioValido]
    public int Anio { get; set; }
    [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "El precio debe ser mayor que cero.")]
    public decimal Precio { get; set; }
    [Required(ErrorMessage = "Seleccione un estado.")]
    [RegularExpression("^(Disponible|Reservado|Mantenimiento)$", ErrorMessage = "Estado no válido.")]
    public string Estado { get; set; } = EstadoVehiculo.Disponible;
}
