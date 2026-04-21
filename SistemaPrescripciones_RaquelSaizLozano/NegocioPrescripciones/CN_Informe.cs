using DatosPrescripciones;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NegocioPrescripciones
{
    public class CN_Informe
    {
        CD_Informe datos= new CD_Informe();
        public List<string> ObtenerCamposResidentes()
        {
            return datos.ObtenerColumnas("RESIDENTE");
        }
        public List<string> ObtenerCamposPrescripcion()
        {
            return datos.ObtenerColumnas("PRESCRIPCION");
        }
        public DataTable ObtenerDatosInforme(List<string> camposResi, List<string> camposPres) 
        { 
            return datos.ObtenerDatos(camposResi, camposPres);
        }
    }
}
