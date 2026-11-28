using System;
using System.Collections.Generic;
using System.Text;

namespace SIstemaReportes_Core.DTOs
{
    public class CambiarPasswordDTO
    {
        public string User { get; set; } = null!;
        public string PasswordTemporal { get; set; } = null!;
        public string PasswordNueva { get; set; } = null!;
        public string ConfirmPassword { get; set; } = null!;

    }
}
