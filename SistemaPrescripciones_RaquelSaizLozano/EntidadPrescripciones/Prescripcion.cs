using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntidadPrescripciones
{
    public class Prescripcion
    {
        public int idPrescripcion {  get; set; }
        public int idResidente {  get; set; }
        public string fechaAlta {  get; set; }
        public string fechaModif {  get; set; }
        public int idUsuarioModif {  get; set; }
        public bool estado {  get; set; }
        public string nombreMed {  get; set; }
        public int pautasDia {  get; set; }
        public string laboratorio { get; set; }
      
        public string nombreResidente { get; set; }
        public string apellido1 {  get; set; }
        public string dni { get; set; }
        public string numeroHab { get; set; }  
    }
}
