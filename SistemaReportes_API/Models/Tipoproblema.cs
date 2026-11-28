using System;
using System.Collections.Generic;

namespace SistemaReportes_API.Models;

public partial class Tipoproblema
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public byte Activo { get; set; }

    public virtual ICollection<Reporte> Reporte { get; set; } = new List<Reporte>();
}
