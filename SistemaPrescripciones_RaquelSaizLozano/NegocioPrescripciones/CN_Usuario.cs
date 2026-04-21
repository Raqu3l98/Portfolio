using DatosPrescripciones;
using EntidadPrescripciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NegocioPrescripciones
{
    public class CN_Usuario
    {
        private CD_Usuario objcd_usuario= new CD_Usuario();
        //Se obtiene todos los usuarios del sistema
        public List<Usuario> Listar()
        {
            return objcd_usuario.Listar();
        }
    }
}
