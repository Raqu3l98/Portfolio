using EntidadPrescripciones;
using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosPrescripciones
{
    public class CD_Prescrpcion
    {

        //Obtengo una lista con todos las prescripciones
        public List<Prescripcion> Listar()
        {
            List<Prescripcion> lista = new List<Prescripcion>();
            try
            {
                using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
                {
                    conexion.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_ListarPrescripciones", conexion)) // Llamo al procedimiento almacenado
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            // Construyo objeto Prescripcion controlando valores nulos
                            while (dr.Read())
                            {
                                lista.Add(new Prescripcion
                                {
                                    //Para que el procedimiento funcione tengo que verificar que no hay valores nulos, si los hay poner un valor por defecto, sino salta error
                                    idPrescripcion = Convert.ToInt32(dr["idPrescripcion"]),
                                    nombreMed = dr["nombreMed"]?.ToString() ?? "",
                                    pautasDia = dr["pautasDia"] != DBNull.Value
                                        ? Convert.ToInt32(dr["pautasDia"])
                                        : 0,
                                    laboratorio = dr["laboratorio"]?.ToString() ?? "",
                                    fechaAlta = dr["fechaAlta"] != DBNull.Value
                                        ? Convert.ToDateTime(dr["fechaAlta"]).ToString("yyyy-MM-dd HH:mm:ss")
                                        : "",
                                    idUsuarioModif = dr["idUsuarioModif"] != DBNull.Value
                                        ? Convert.ToInt32(dr["idUsuarioModif"])
                                        : 0,
                                    fechaModif = dr["fechaModif"] != DBNull.Value
                                        ? Convert.ToDateTime(dr["fechaModif"]).ToString("yyyy-MM-dd HH:mm:ss")
                                        : "",
                                    estado = dr["estado"] != DBNull.Value
                                        ? Convert.ToBoolean(dr["estado"])
                                        : false,
                                    idResidente = Convert.ToInt32(dr["idResidente"]),
                                    nombreResidente = dr["nombreResidente"]?.ToString() ?? "",
                                    apellido1 = dr["apellido1"]?.ToString() ?? "",
                                    dni = dr["dni"]?.ToString() ?? "",
                                    numeroHab = dr["numeroHab"]?.ToString() ?? ""
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lista = new List<Prescripcion>();// Si hay error, devuelvo lista vacía               
                System.Diagnostics.Debug.WriteLine($"Error en CD_Prescripcion.Listar(): {ex.Message}");
            }
            return lista;
        }
        //Creo una nueva prescripción
        public void Crear(Prescripcion prescripcion)
        {
            using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
            {
                conexion.Open();
                using (SqlCommand cmd = new SqlCommand("sp_CrearPrescripcion", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    // Paso parámetros al procedimiento
                    cmd.Parameters.AddWithValue("@idResidente", prescripcion.idResidente);
                    cmd.Parameters.AddWithValue("@nombreMedicacion", prescripcion.nombreMed);
                    cmd.Parameters.AddWithValue("@pautasDia", prescripcion.pautasDia);
                    cmd.Parameters.AddWithValue("@laboratorio", prescripcion.laboratorio);
                    cmd.Parameters.AddWithValue("@estado", prescripcion.estado);
                    cmd.Parameters.AddWithValue("@idUsuarioModif", prescripcion.idUsuarioModif);
                    cmd.ExecuteNonQuery();// Ejecuto sin esperar resultados
                }
            }
        }
        //Edito prescripciones que hay en el sistema
        public void Editar(Prescripcion prescripcion)
        {
            using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
            {
                conexion.Open();
                using (SqlCommand cmd = new SqlCommand("sp_EditarPrescripcion", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idPrescripcion", prescripcion.idPrescripcion);
                    cmd.Parameters.AddWithValue("@nombreMedicacion", prescripcion.nombreMed);
                    cmd.Parameters.AddWithValue("@pautasDia", prescripcion.pautasDia);
                    cmd.Parameters.AddWithValue("@laboratorio", prescripcion.laboratorio);
                    cmd.Parameters.AddWithValue("@estado", prescripcion.estado);
                    cmd.Parameters.AddWithValue("@idUsuarioModif", prescripcion.idUsuarioModif);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        //Marco una prescripcion como inactiva
        public void MarcarInactivo(int idPrescripcion, int idUsuarioModif)
        {
            using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
            {
                conexion.Open();
                using (SqlCommand cmd = new SqlCommand("sp_MarcarInactivoPrescripcion", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idPrescripcion", idPrescripcion);
                    cmd.Parameters.AddWithValue("@idUsuarioModif", idUsuarioModif);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Elimino la prescripción de la base de datos
        public void Eliminar(int idPrescripcion)
        {
            using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
            {
                conexion.Open();
                using (SqlCommand cmd = new SqlCommand("sp_EliminarPrescripcion", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idPrescripcion", idPrescripcion);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        //Busco residente por Id
        public Residente ResidenteporId(int idResidente)
        {
            Residente residente = null;
            using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
            {
                conexion.Open();
                using (SqlCommand cmd = new SqlCommand("sp_ObtenerResidentePorId", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idResidente", idResidente);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            residente = new Residente
                            {
                                nombre = reader["nombreResidente"]?.ToString() ?? "",
                                apellido1 = reader["apellido1"]?.ToString() ?? "",
                                dni = reader["dni"]?.ToString() ?? "",
                                numeroHab = reader["numeroHab"] != DBNull.Value ? Convert.ToInt32(reader["numeroHab"]):0,
                            };
                        }
                    }
                }

            }
            return residente;
        }
        //Busco prescripciones según un filtro y valor de la búqueda
        public List<Prescripcion> Buscar(string filtro,string busqueda)
        {
            List<Prescripcion> listaFiltrada=new List<Prescripcion>();
            using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
            {
                conexion.Open();
                StringBuilder query= new StringBuilder();
                // Construyo SELECT con JOIN entre prescripción y residente
                query.AppendLine("SELECT p.idPrescripcion, p.NombreMedicacion, p.PautasDia, p.Laboratorio, p.FechaAlta,");
                query.AppendLine("p.FechaModificacion, p.idUsuarioModificacion, p.Estado, r.idResidente, r.Nombre AS nombreResidente, r.Apellido1, r.DNI, r.NumeroHabitacion");
                query.AppendLine("FROM PRESCRIPCION p");
                query.AppendLine("INNER JOIN RESIDENTE r ON p.idResidente = r.idResidente");
                // Dependiendo del filtro elegido construyo el WHERE
                if (filtro.Equals("idResidente"))
                {
                    query.AppendLine("WHERE r.idResidente=@busqueda");
                }
                else if (filtro.Equals("Nombre"))
                {
                    query.AppendLine("WHERE r.Nombre LIKE @busqueda");
                }
                else if (filtro.Equals("Apellido1"))
                {
                    query.AppendLine("WHERE r.Apellido1 LIKE @busqueda");
                }
                else if (filtro.Equals("NumeroHabitacion"))
                {
                    query.AppendLine("WHERE r.NumeroHabitacion=@busqueda");
                }
                else if (filtro.Equals("Estado"))
                {
                    query.AppendLine("WHERE p.Estado=@busqueda");
                }
                using (SqlCommand cmd = new SqlCommand(query.ToString(), conexion))
                {
                    // Configuración del parámetro según filtro
                    if (filtro.Equals("idResidente") || filtro.Equals("NumeroHabitacion"))
                    {
                        if (!int.TryParse(busqueda, out int valorInt))
                            return new List<Prescripcion>();

                        cmd.Parameters.AddWithValue("@busqueda", valorInt);
                    }
                    else if (filtro.Equals("Estado"))
                    {
                        cmd.Parameters.AddWithValue("@busqueda", busqueda == "Activo" ? 1 : 0);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@busqueda", "%" + busqueda + "%");
                    }

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            //Refuerzo la consulta de búsqueda para que no pete por valores nulos
                            listaFiltrada.Add(new Prescripcion
                            {
                                idPrescripcion = dr["idPrescripcion"] != DBNull.Value ? Convert.ToInt32(dr["idPrescripcion"]) : 0,
                                nombreMed = dr["NombreMedicacion"]?.ToString() ?? "",
                                pautasDia = dr["PautasDia"] != DBNull.Value ? Convert.ToInt32(dr["PautasDia"]) : 0,
                                laboratorio = dr["Laboratorio"]?.ToString() ?? "",
                                fechaAlta = dr["FechaAlta"] != DBNull.Value ? Convert.ToDateTime(dr["FechaAlta"]).ToString("yyyy-MM-dd HH:mm:ss") : "",
                                fechaModif = dr["FechaModificacion"] != DBNull.Value ? Convert.ToDateTime(dr["FechaModificacion"]).ToString("yyyy-MM-dd HH:mm:ss") : "",
                                idUsuarioModif = dr["idUsuarioModificacion"] != DBNull.Value ? Convert.ToInt32(dr["idUsuarioModificacion"]) : 0,
                                estado = dr["Estado"] != DBNull.Value ? Convert.ToBoolean(dr["Estado"]) : false,
                                idResidente = dr["idResidente"] != DBNull.Value ? Convert.ToInt32(dr["idResidente"]) : 0,
                                nombreResidente = dr["nombreResidente"]?.ToString() ?? "",
                                apellido1 = dr["Apellido1"]?.ToString() ?? "",
                                dni = dr["DNI"]?.ToString() ?? "",
                                numeroHab = dr["NumeroHabitacion"]?.ToString() ?? ""
                            });
                        }
                    }
                }
            }
            return listaFiltrada;
        }        
    }
}
