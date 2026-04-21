using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaNegocios
{
    public class CN_Rol
    {
        private CD_Rol objcd_rol = new CD_Rol();
        public List<Rol> CNListar()
        {
            return objcd_rol.Listar();
        }
    }
}
