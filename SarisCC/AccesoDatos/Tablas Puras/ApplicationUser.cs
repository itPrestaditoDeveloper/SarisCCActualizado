using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Tablas_Puras
{
    public class ApplicationUser : IdentityUser<string>
    {
        //esta clase hereda las tablas de Identity, si se quiere agregar mas campos seria agregarlos aqui.... creo XD --Edgardito 26/08/2025
    }
}
