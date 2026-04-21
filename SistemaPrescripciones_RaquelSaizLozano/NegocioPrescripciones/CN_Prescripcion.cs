using DatosPrescripciones;
using EntidadPrescripciones;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NegocioPrescripciones
{
    public class CN_Prescripcion
    {
        CD_Prescrpcion objcd_Prescrpcion=new CD_Prescrpcion();
         //Obtengo todas las prescripciones con información del residente
       public List<Prescripcion> Listar()
        {
            return objcd_Prescrpcion.Listar();
        }

        //Creo un nuevo registro de prescripción para un/a residente
        public void Crear(Prescripcion prescripcion)
        {
            objcd_Prescrpcion.Crear(prescripcion);
        }
        //Actualizo la información de una prescripción del sistema
        public void Editar(Prescripcion prescripcion)
        {
            objcd_Prescrpcion.Editar(prescripcion);
        }
        //Marco como inactiva una prescripción del sistema
        public void MarcarInactivo(int idPrescripcion, int idUsuarioModif)
        {
            objcd_Prescrpcion.MarcarInactivo(idPrescripcion, idUsuarioModif);
        }
        //Elimino de la base de datos la prescripción
        public void Eliminar(int idPrescripcion)
        {
            objcd_Prescrpcion.Eliminar(idPrescripcion);
        }
        public Residente ResidenteporId(int idPrescripcion)
        {
            return objcd_Prescrpcion.ResidenteporId(idPrescripcion);
        }
        public List<Prescripcion> Buscar(string filtro, string busqueda)
        {
            return objcd_Prescrpcion.Buscar(filtro, busqueda);
        }
    }
}
