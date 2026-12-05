using System.Text.Json.Serialization;

namespace SistemaReportes_Client.Models;

public sealed class SignedInAccount
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
}

public sealed class DepartmentDto
{
    public int Id { get; set; }
    public string Identificador { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public sealed class CatalogItemDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public sealed class ReportListItemDto
{
    public int Id { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int Estado { get; set; }
    public int Urgencia { get; set; }
    public DateTime FechaCreacion { get; set; }
    public string? Departamento { get; set; }
    public string Lugar { get; set; } = string.Empty;
    public string TipoProblema { get; set; } = string.Empty;
    public string EstadoTexto => Estado switch
    {
        1 => "Pendiente",
        2 => "Resuelto",
        3 => "Cerrado",
        4 => "Reabierto",
        _ => "Desconocido"
    };
    public string UrgenciaTexto => Urgencia switch
    {
        1 => "Baja",
        2 => "Media",
        3 => "Alta",
        _ => "Desconocida"
    };
}

public sealed class ReportDetailDto
{
    public int Id { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int Estado { get; set; }
    public int Urgencia { get; set; }
    public DateTime FechaCreacion { get; set; }
    public string Departamento { get; set; } = string.Empty;
    public string Lugar { get; set; } = string.Empty;
    public string TipoProblema { get; set; } = string.Empty;
    public List<CommentDto> Comentarios { get; set; } = [];
    public List<HistoryDto> Historial { get; set; } = [];
    public string EstadoTexto => Estado switch
    {
        1 => "Pendiente",
        2 => "Resuelto",
        3 => "Cerrado",
        4 => "Reabierto",
        _ => "Desconocido"
    };
    public string UrgenciaTexto => Urgencia switch
    {
        1 => "Baja",
        2 => "Media",
        3 => "Alta",
        _ => "Desconocida"
    };
}

public sealed class CommentDto
{
    public int Id { get; set; }
    public string Texto { get; set; } = string.Empty;
    public DateTime FechaComentario { get; set; }
    public string Autor { get; set; } = string.Empty;
}

public sealed class HistoryDto
{
    public int Id { get; set; }
    public string TipoEvento { get; set; } = string.Empty;
    public DateTime FechaEvento { get; set; }
    public string? ValorAnterior { get; set; }
    public string? ValorNuevo { get; set; }
    public string Autor { get; set; } = string.Empty;
}

public sealed class CreatedReportDto
{
    public int Id { get; set; }
    public int Estado { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public sealed class MonthlySummaryItemDto
{
    public int IdTipoProblema { get; set; }
    public string TipoProblema { get; set; } = string.Empty;
    public int Total { get; set; }
}

public sealed class MessageDto
{
    public string? Mensaje { get; set; }
}
