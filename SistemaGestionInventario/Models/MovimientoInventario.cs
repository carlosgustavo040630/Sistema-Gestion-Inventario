using System.ComponentModel.DataAnnotations;

namespace SistemaGestionInventario.Models;

public class MovimientoInventario
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    public Producto? Producto { get; set; }

    [Required]
    [Display(Name = "Tipo de movimiento")]
    public TipoMovimiento Tipo { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
    [Display(Name = "Cantidad")]
    public int Cantidad { get; set; }

    [Display(Name = "Fecha del movimiento")]
    [DataType(DataType.DateTime)]
    public DateTime FechaMovimiento { get; set; } = DateTime.Now;

    [StringLength(500, ErrorMessage = "La observación no puede superar los 500 caracteres.")]
    [Display(Name = "Observación")]
    public string? Observacion { get; set; }
}
