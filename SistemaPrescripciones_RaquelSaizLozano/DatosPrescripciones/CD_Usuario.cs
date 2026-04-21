using EntidadPrescripciones;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosPrescripciones
{
    public class CD_Usuario
    {
        public List<Usuario> Listar()
        {
            List<Usuario> lista = new List<Usuario>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.cadena))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select u.idUsuario,u.Alias,u.Clave,u.idRol,u.FechaAlta,u.FechaModificacion,u.idUsuarioModificacion,u.Estado AS EstadoUsuario,u.Nombre,u.DNI," +
                        "r.idRol,r.Descripcion,r.FechaCreacion,r.Estado AS EstadoRol from USUARIO u");
                    query.AppendLine("inner join ROL r on u.idRol=r.idRol");
                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;
                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Usuario
                            {
                                idUsuario = Convert.ToInt32(dr["idUsuario"]),
                                alias = dr["Alias"].ToString(),
                                clave = dr["Clave"].ToString(),
                                idRol = Convert.ToInt32(dr["idRol"]),
                                fechaAlta = dr["FechaAlta"].ToString(),
                                fechaModif = dr["FechaModificacion"].ToString(),
                                idUsuarioModif = Convert.ToInt32(dr["idUsuarioModificacion"]),
                                Estado = Convert.ToBoolean(dr["EstadoUsuario"]),
                                nombre = dr["Nombre"].ToString(),
                                dni = dr["DNI"].ToString(),
                                objRol=new Rol() { idRol = Convert.ToInt32(dr["IdRol"]), descripcion = dr["Descripcion"].ToString(), fechaRegistro = dr["FechaCreacion"].ToString(), estado = Convert.ToBoolean(dr["EstadoRol"]) },

                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    lista = new List<Usuario>();
                }
            }
            return lista;
        }
    }
}
