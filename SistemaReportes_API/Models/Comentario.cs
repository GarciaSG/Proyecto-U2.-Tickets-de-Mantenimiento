using System;
using System.Collections.Generic;

namespace SistemaReportes_API.Models;

public partial class Comentario
{
    public int Id { get; set; }

    public int IdReporte { get; set; }

    public string Texto { get; set; } = null!;

    public int IdCuentaAutor { get; set; }

    public DateTime FechaComentario { get; set; }

    public virtual Cuenta IdCuentaAutorNavigation { get; set; } = null!;

    public virtual Reporte IdReporteNavigation { get; set; } = null!;
}
