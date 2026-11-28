using System;
using System.Collections.Generic;

namespace SistemaReportes_API.Models;

public partial class Reporte
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = null!;

    public int IdTipoProblema { get; set; }

    public int IdLugar { get; set; }

    public int IdCuenta { get; set; }

    public sbyte Estado { get; set; }

    public sbyte Urgencia { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaResolucionActual { get; set; }

    public DateTime? FechaCierreActual { get; set; }

    public DateTime? FechaReaperturaActual { get; set; }

    public virtual ICollection<Comentario> Comentario { get; set; } = new List<Comentario>();

    public virtual ICollection<Historialreporte> Historialreporte { get; set; } = new List<Historialreporte>();

    public virtual Cuenta IdCuentaNavigation { get; set; } = null!;

    public virtual Lugar IdLugarNavigation { get; set; } = null!;

    public virtual Tipoproblema IdTipoProblemaNavigation { get; set; } = null!;
}
