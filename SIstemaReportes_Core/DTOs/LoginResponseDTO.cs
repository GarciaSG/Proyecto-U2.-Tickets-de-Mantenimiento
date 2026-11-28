using System;
using System.Collections.Generic;
using System.Text;

namespace SIstemaReportes_Core.DTOs
{
    public class LoginResponseDTO
    {
        public bool DebeCambiarPassword { get; set; }
        public string? Jwt { get; set; }
        public string? RefreshToken { get; set; }
        public string? TokenCambioPassword { get; set; }
    }
}
