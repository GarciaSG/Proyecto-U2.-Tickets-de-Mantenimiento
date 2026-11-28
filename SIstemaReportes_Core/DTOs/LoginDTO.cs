using System;
using System.Collections.Generic;
using System.Text;

namespace SIstemaReportes_Core.DTOs
{
    public class LoginDTO
    {
        public string User { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
