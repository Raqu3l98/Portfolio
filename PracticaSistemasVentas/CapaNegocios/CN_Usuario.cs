using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class CN_Usuario
    {
        private CD_Usuario objcd_usuario = new CD_Usuario();
        public List<Usuario> Listar()
        {
            return objcd_usuario.Listar();
        }
        public int Registrar(Usuario obj, out string Mensaje)
        {
            Mensaje=string.Empty;
            if (obj.Documento == "")
            {
                Mensaje += "Es necesario el documento del usuario\n";
            }
            if (obj.NombreCompleto=="")
            {
                Mensaje += "Es necesario el nombre completo del usuario\n";
            }
            if (obj.clave == "")
            {
                Mensaje += "Es necesaria la contraseña del usuario";
            }
            if (Mensaje != string.Empty)
            {
                return 0;
            }
            else
            {
                return objcd_usuario.Registrar(obj, out Mensaje);
            }
    }
}
