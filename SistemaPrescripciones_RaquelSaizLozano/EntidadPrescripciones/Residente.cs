using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntidadPrescripciones
{
    public class Residente
    {
        public int idResidente {  get; set; }
        public int numeroHab {  get; set; }
        public string fechaEntrada {  get; set; }
        public string fechaSalida { get; set; }
        public string motivSalida { get; set; }
        public string fechaModif { get; set; }
        public int idUsuarioModif { get; set; }
        public bool estado {  get; set; }
        public string nombre { get; set; }
        public string apellido1 {  get; set; }
        public string apellido2 { get; set; }
        public string dni {  get; set; }
    }
}
