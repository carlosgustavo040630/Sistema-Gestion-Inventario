namespace SistemaGestionInventario.Models;

public class DashboardViewModel
{
    public int TotalProductos { get; set; }
    public int TotalUnidades { get; set; }
    public int ProductosBajoInventario { get; set; }
    public IReadOnlyList<MovimientoInventario> MovimientosRecientes { get; set; } = [];
}
