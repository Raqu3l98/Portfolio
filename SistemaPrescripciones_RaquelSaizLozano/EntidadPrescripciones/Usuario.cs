using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntidadPrescripciones
{
    public class Usuario
    {
        public int idUsuario {  get; set; }
        public string alias { get; set; }
        public string clave { get; set; }
        public int idRol {  get; set; }
        public string fechaAlta {  get; set; }
        public string fechaModif {  get; set; }
        public int idUsuarioModif {  get; set; }
        public bool Estado { get; set; }
        public string nombre {  get; set; }
        public string dni { get; set; } 
        public Rol objRol { get; set; }
    }
}
