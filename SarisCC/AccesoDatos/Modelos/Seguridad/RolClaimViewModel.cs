using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Modelos.Seguridad
{
    public class RolClaimViewModel
    {
        public string fcIdRol { get; set; } = default!;
        public string fcTipo { get; set; } = default!;   // p.ej. "Tickets"
        public string fcValor { get; set; } = default!;  // p.ej. "Write"
    }
}
