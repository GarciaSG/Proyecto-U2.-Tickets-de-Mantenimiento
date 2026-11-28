using System;
using System.Collections.Generic;
using System.Text;

namespace SIstemaReportes_Core.DTOs
{
    public class RestablecerPasswordDTO
    {
        public string PasswordTemporal { get; set; } = null!;
        public string ConfirmPassword { get; set; } = null!;

    }

}

