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
    public class CD_Residente
    {
        //Inserto un nuevo registro de residente en la base de datos. Por defecto la fecha de salida y su motivo se introducen como valores nulos
        public void Crear(Residente nuevoResidente)
        {
            //Aunque se produzca un error la conexión se cerrará gracias a using
            using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
            {
                conexion.Open();
                //Guardo el nuevo registro con INSERT
                using (SqlCommand cmd = new SqlCommand("INSERT INTO RESIDENTE(Nombre, Apellido1, Apellido2, DNI, NumeroHabitacion, FechaEntrada, FechaSalida, MotivoSalida, Estado, idUsuarioModificacion, FechaModificacion) " +
               "VALUES (@Nombre, @Apellido1, @Apellido2, @DNI, @NumeroHabitacion, @FechaEntrada, @FechaSalida, @MotivoSalida, @Estado, @idUsuarioModificacion, @FechaModificacion)", conexion))
                {
                    //Agrego todos los parámetros necesarios para el INSERT
                    cmd.Parameters.AddWithValue("@Nombre", nuevoResidente.nombre);
                    cmd.Parameters.AddWithValue("@Apellido1", nuevoResidente.apellido1);
                    cmd.Parameters.AddWithValue("@Apellido2", nuevoResidente.apellido2);
                    cmd.Parameters.AddWithValue("@DNI", nuevoResidente.dni);
                    cmd.Parameters.AddWithValue("@NumeroHabitacion", nuevoResidente.numeroHab);

                    // Convertimos las fechas string a DateTime antes de insertar
                    cmd.Parameters.AddWithValue("@FechaEntrada", Convert.ToDateTime(nuevoResidente.fechaEntrada));
                    //Paso el valor de nulo con DBNull.Value ya que al crear el residente todavia no deberia haber salido de la residencia
                    cmd.Parameters.AddWithValue("@FechaSalida", DBNull.Value);
                    cmd.Parameters.AddWithValue("@MotivoSalida", DBNull.Value);

                    // Estado como bit (bool)
                    cmd.Parameters.AddWithValue("@Estado", nuevoResidente.estado);

                    cmd.Parameters.AddWithValue("@idUsuarioModificacion", nuevoResidente.idUsuarioModif);
                    cmd.Parameters.AddWithValue("@FechaModificacion", Convert.ToDateTime(nuevoResidente.fechaModif));
                    cmd.ExecuteNonQuery();
                }

            }
        }

        //Obtengo una lista con todos los residentes
        public List<Residente> Listar()
        {
            List<Residente> listaResidentes = new List<Residente>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.cadena))
            {
                try
                {
                    //Construyo la consulta de SELECT
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select idResidente,NumeroHabitacion,FechaEntrada,FechaSalida,MotivoSalida," +
                        "FechaModificacion,idUsuarioModificacion,Estado,Nombre,Apellido1,Apellido2,DNI");
                    query.AppendLine("from BDPRESCRIPCIONES_RaquelSaizLozano.dbo.RESIDENTE;");
                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;
                    oConexion.Open();
                    //Fila por fila voy leyendo los resultados y los añado al objeto tipo List
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Al leer cada campo desde el SqlDataReader comprobamos primero si el valor es DBNull (nulo en la base de datos).
                            // Si no es nulo, lo convertimos al tipo correspondiente (int, bool, DateTime).
                            // Si es nulo, asignamos un valor por defecto (0 para enteros, "" para cadenas, false para booleanos).
                            // De esta forma evitamos excepciones InvalidCastException cuando la base de datos devuelve valores nulos.
                            listaResidentes.Add(new Residente
                            {
                                idResidente = dr["idResidente"] != DBNull.Value ? Convert.ToInt32(dr["idResidente"]) : 0,
                                numeroHab = dr["NumeroHabitacion"] != DBNull.Value ? Convert.ToInt32(dr["NumeroHabitacion"]) : 0,
                                fechaEntrada = dr["FechaEntrada"] != DBNull.Value ? Convert.ToDateTime(dr["FechaEntrada"]).ToString("yyyy-MM-dd HH:mm:ss") : "",
                                fechaSalida = dr["FechaSalida"] != DBNull.Value ? Convert.ToDateTime(dr["FechaSalida"]).ToString("yyyy-MM-dd HH:mm:ss") : "",
                                motivSalida = dr["MotivoSalida"]?.ToString() ?? "",
                                fechaModif = dr["FechaModificacion"] != DBNull.Value ? Convert.ToDateTime(dr["FechaModificacion"]).ToString("yyyy-MM-dd HH:mm:ss") : "",
                                idUsuarioModif = dr["idUsuarioModificacion"] != DBNull.Value ? Convert.ToInt32(dr["idUsuarioModificacion"]) : 0,
                                estado = dr["Estado"] != DBNull.Value ? Convert.ToBoolean(dr["Estado"]) : false,
                                nombre = dr["Nombre"]?.ToString() ?? "",
                                apellido1 = dr["Apellido1"]?.ToString() ?? "",
                                apellido2 = dr["Apellido2"]?.ToString() ?? "",
                                dni = dr["DNI"]?.ToString() ?? ""

                            });
                        }
                    }
                }
                //Si salta error devuelvo un List vacío
                catch (Exception ex)
                {
                    listaResidentes = new List<Residente>();
                }
            }
            return listaResidentes;
        }
        //Actualizo los datos de un residente
        public void Editar(Residente residenteAEditar)
        {
            using (SqlConnection oConexion = new SqlConnection(Conexion.cadena))
            {
                oConexion.Open();
                //Construyo la consulta de UPDATE
                StringBuilder query = new StringBuilder();
                query.AppendLine("UPDATE RESIDENTE SET Nombre=@Nombre,Apellido1=@Apellido1,Apellido2=@Apellido2,DNI=@DNI,NumeroHabitacion=@NumeroHabitacion," +
                    "FechaEntrada=@FechaEntrada, FechaSalida=@FechaSalida,MotivoSalida=@MotivoSalida, Estado=@Estado," +
                    "idUsuarioModificacion=@idUsuarioModificacion, FechaModificacion=@FechaModificacion");
                query.AppendLine("WHERE idResidente=@idResidente;");
                using (SqlCommand cmd = new SqlCommand(query.ToString(), oConexion))
                {
                    //Parámetros necesarios para el UPDATE
                    cmd.Parameters.AddWithValue("@idResidente", residenteAEditar.idResidente);
                    cmd.Parameters.AddWithValue("@Nombre", residenteAEditar.nombre);
                    cmd.Parameters.AddWithValue("@Apellido1", residenteAEditar.apellido1);
                    cmd.Parameters.AddWithValue("@Apellido2", residenteAEditar.apellido2);
                    cmd.Parameters.AddWithValue("@DNI", residenteAEditar.dni);
                    cmd.Parameters.AddWithValue("@NumeroHabitacion", residenteAEditar.numeroHab);

                    // Convierto los datos de tipo datetime para la base de datos
                    cmd.Parameters.AddWithValue("@FechaEntrada", Convert.ToDateTime(residenteAEditar.fechaEntrada));
                    //Si no se ha elegido una fecha de salida se pone el valor a nulo
                    if (string.IsNullOrWhiteSpace(residenteAEditar.fechaSalida))
                        cmd.Parameters.AddWithValue("@FechaSalida", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@FechaSalida", Convert.ToDateTime(residenteAEditar.fechaSalida));

                    cmd.Parameters.AddWithValue("@MotivoSalida", residenteAEditar.motivSalida);
                    cmd.Parameters.AddWithValue("@Estado", residenteAEditar.estado);
                    cmd.Parameters.AddWithValue("@idUsuarioModificacion", residenteAEditar.idUsuarioModif);
                    cmd.Parameters.AddWithValue("@FechaModificacion", Convert.ToDateTime(residenteAEditar.fechaModif));

                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Compruebo si un residente tiene prescripciones o no para poder eliminarlo de la base de datos
        public bool TienePrescripciones(int idResidente)
        {
            using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
            {
                conexion.Open();
                //Hago un conteo de todas las prescripciones asociadas al residente
                string query = "SELECT COUNT(*) FROM PRESCRIPCION WHERE idResidente=@idResidente;";
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@idResidente", idResidente);
                    // ExecuteScalar devuelve el valor de la primera columna de la primera fila para realizar el conteo más fácilmete
                    int conteo = (int)cmd.ExecuteScalar();
                    //Se devuelve true en el caso de que haya al menos una prescripcion
                    return conteo > 0;
                }
            }
        }

        //Marco el/la residente como inactivo y se registra la fecha y motivo de salida
        public void ResidenteInactivo(int idResidente, string motivoSalida, int idUsuario)
        {
            using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
            {
                conexion.Open();
                StringBuilder query = new StringBuilder();
                query.AppendLine("UPDATE RESIDENTE SET Estado=0," +// Marco el/la residente como inactivo
                    "FechaSalida=@FechaSalida,MotivoSalida=@MotivoSalida,FechaModificacion=@FechaModificacion,idUsuarioModificacion = @idUsuarioModificacion");
                query.AppendLine("WHERE idResidente=@idResidente;");
                using (SqlCommand cmd = new SqlCommand(query.ToString(), conexion))
                {
                    cmd.Parameters.AddWithValue("@idResidente", idResidente);
                    cmd.Parameters.AddWithValue("@FechaSalida", DateTime.Now);
                    cmd.Parameters.AddWithValue("@MotivoSalida", motivoSalida);
                    cmd.Parameters.AddWithValue("@FechaModificacion", DateTime.Now);
                    cmd.Parameters.AddWithValue("@idUsuarioModificacion", idUsuario);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Borro de la base de datos al residente, solo si no tiene prescripciones asocidadas
        public void EliminarResidente(int idResidente)
        {
            using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
            {
                conexion.Open();
                string query = "DELETE FROM RESIDENTE WHERE idResidente=@idResidente;";
                using (SqlCommand cmd = new SqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@idResidente", idResidente);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Filtra los residentes según ID,nombre, primer apellido, habitació o estado
        public List<Residente> Buscar(string filtro, string busqueda)
        {
            List<Residente> listaFiltrada = new List<Residente>();
            using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
            {
                conexion.Open();
                StringBuilder query = new StringBuilder();
                query.AppendLine("SELECT idResidente, NumeroHabitacion, FechaEntrada, FechaSalida, MotivoSalida, FechaModificacion, idUsuarioModificacion, Estado, Nombre, Apellido1, Apellido2, DNI");
                query.AppendLine("FROM RESIDENTE");

                //Según el filtro se construye el WHERE
                if (filtro.Equals("idResidente"))
                {
                    query.AppendLine("WHERE idResidente LIKE @busqueda");
                }
                if (filtro.Equals("Nombre"))
                {
                    query.AppendLine("WHERE Nombre LIKE @busqueda");
                }
                else if (filtro.Equals("Apellido1"))
                {
                    query.AppendLine("WHERE Apellido1 LIKE @busqueda");
                }
                else if (filtro.Equals("Apellido2"))
                {
                    query.AppendLine("WHERE Apellido2 LIKE @busqueda");
                }
                else if (filtro.Equals("NumeroHabitacion"))
                {
                    query.AppendLine("WHERE NumeroHabitacion = @busqueda");
                }
                else if (filtro.Equals("Estado"))
                {
                    query.AppendLine("WHERE Estado = @busqueda");
                }

                using (SqlCommand cmd = new SqlCommand(query.ToString(), conexion))
                {
                    //Configuro el parámetro según el tipo de filtro
                    if (filtro.Equals("idResidente") || filtro.Equals("NumeroHabitacion"))
                    {
                        if (!int.TryParse(busqueda, out int valorInt)) //Para valores numéricos me aseguro que el valor sea un número
                            return new List<Residente>(); 

                        cmd.Parameters.AddWithValue("@busqueda", valorInt);
                    }
                    else if (filtro.Equals("Estado"))
                    {
                        cmd.Parameters.AddWithValue("@busqueda", busqueda == "Activo" ? 1 : 0); //Si es "Activo" el texto de búqueda el valor es 1 sino es 0
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@busqueda", "%" + busqueda + "%"); //Si es texto la busqueda se usa LIKE
                    }
                    //Ejecuto la consulta dependiendo del filtro y lleno la lista de residentes que coinciden con ese criterio
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        { //Controlo por si hay valores nulos y no pete
                            listaFiltrada.Add(new Residente
                            {
                                idResidente = dr["idResidente"] != DBNull.Value ? Convert.ToInt32(dr["idResidente"]) : 0,
                                numeroHab = dr["NumeroHabitacion"] != DBNull.Value ? Convert.ToInt32(dr["NumeroHabitacion"]) : 0,
                                fechaEntrada = dr["FechaEntrada"] != DBNull.Value ? Convert.ToDateTime(dr["FechaEntrada"]).ToString("yyyy-MM-dd HH:mm:ss") : "",
                                fechaSalida = dr["FechaSalida"] != DBNull.Value ? Convert.ToDateTime(dr["FechaSalida"]).ToString("yyyy-MM-dd HH:mm:ss") : "",
                                motivSalida = dr["MotivoSalida"]?.ToString() ?? "",
                                fechaModif = dr["FechaModificacion"] != DBNull.Value ? Convert.ToDateTime(dr["FechaModificacion"]).ToString("yyyy-MM-dd HH:mm:ss") : "",
                                idUsuarioModif = dr["idUsuarioModificacion"] != DBNull.Value ? Convert.ToInt32(dr["idUsuarioModificacion"]) : 0,
                                estado = dr["Estado"] != DBNull.Value ? Convert.ToBoolean(dr["Estado"]) : false,
                                nombre = dr["Nombre"]?.ToString() ?? "",
                                apellido1 = dr["Apellido1"]?.ToString() ?? "",
                                apellido2 = dr["Apellido2"]?.ToString() ?? "",
                                dni = dr["DNI"]?.ToString() ?? "",

                            });
                        }
                    }
                }
            }
            return listaFiltrada;
        }
    }

}
