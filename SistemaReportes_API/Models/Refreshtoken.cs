using System;
using System.Collections.Generic;

namespace SistemaReportes_API.Models;

public partial class Refreshtoken
{
    public int Id { get; set; }

    public int IdCuenta { get; set; }

    public string TokenHash { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public DateTime FechaExpiracion { get; set; }

    public byte Revocado { get; set; }

    public virtual Cuenta IdCuentaNavigation { get; set; } = null!;
}
