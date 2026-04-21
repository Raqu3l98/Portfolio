using DatosPrescripciones;
using EntidadPrescripciones;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NegocioPrescripciones
{
    public class CN_Residente
    {
        private CD_Residente objcd_residentes= new CD_Residente();        

        //Se obtienen todos los residentes del sistema
        public List<Residente> Listar()
        {
            return objcd_residentes.Listar();
        }

        //Se crea un/a nuevo residente en el sistema
        public void Crear(Residente residente)
        {
            objcd_residentes.Crear(residente);
        }

        //Actualiza los datos de un/a residente del sistema
        public void Editar(Residente residenteAEditar)
        {
            objcd_residentes.Editar(residenteAEditar);
        }
         //Se comprueba si el/la residente seleccionado tiene prescripciones
        public bool TienePrescripciones(int idResidente)
        {
          return objcd_residentes.TienePrescripciones(idResidente);
        }

        //Se marca el/la residente como inactivo/a
        public void ResidenteInactivo(int idResidente, string motivoSalida, int idUsuario)
        {
            objcd_residentes.ResidenteInactivo(idResidente,motivoSalida,idUsuario);
        }

        //Elimina el/la residente del sistema
        public void EliminarResidente(int idResidente)
        {
            objcd_residentes.EliminarResidente(idResidente);
        }
         //Busco residentes degún filtros
        public List<Residente> Buscar(string? filtro, string busqueda)
        {
            return objcd_residentes.Buscar(filtro, busqueda);
        }
    }
}
