using System;
using System.Collections.Generic;

namespace SistemaReportes_API.Models;

public partial class Cuenta
{
    public int Id { get; set; }

    public string Identificador { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public sbyte TipoCuenta { get; set; }

    public byte Activo { get; set; }

    public byte DebeCambiarPassword { get; set; }

    public sbyte? TipoCuentaUnica { get; set; }

    public virtual ICollection<Comentario> Comentario { get; set; } = new List<Comentario>();

    public virtual ICollection<Historialreporte> Historialreporte { get; set; } = new List<Historialreporte>();

    public virtual ICollection<Refreshtoken> Refreshtoken { get; set; } = new List<Refreshtoken>();

    public virtual ICollection<Reporte> Reporte { get; set; } = new List<Reporte>();
}
