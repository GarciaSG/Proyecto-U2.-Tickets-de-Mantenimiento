using System;
using System.Collections.Generic;

namespace SistemaReportes_API.Models;

public partial class Historialreporte
{
    public int Id { get; set; }

    public int IdReporte { get; set; }

    public sbyte TipoEvento { get; set; }

    public DateTime FechaEvento { get; set; }

    public int IdCuentaAutor { get; set; }

    public string? ValorAnterior { get; set; }

    public string? ValorNuevo { get; set; }

    public virtual Cuenta IdCuentaAutorNavigation { get; set; } = null!;

    public virtual Reporte IdReporteNavigation { get; set; } = null!;
}
