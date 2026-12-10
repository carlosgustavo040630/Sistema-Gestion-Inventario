using System.ComponentModel.DataAnnotations;

namespace SistemaGestionInventario.Models;

public class MovimientoInventarioViewModel
{
    [Required(ErrorMessage = "Seleccione un producto.")]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
    [Display(Name = "Cantidad")]
    public int Cantidad { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    [Display(Name = "Fecha del movimiento")]
    [DataType(DataType.DateTime)]
    public DateTime FechaMovimiento { get; set; } = DateTime.Now;

    [StringLength(500, ErrorMessage = "La observación no puede superar los 500 caracteres.")]
    [Display(Name = "Observación")]
    public string? Observacion { get; set; }
}
