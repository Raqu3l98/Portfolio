using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosPrescripciones
{
    public class CD_Informe
    {
        public List<string> ObtenerColumnas(string nombreTabla)
        {
            List<string> columnas = new List<string>();
            using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
            {
                string query = @"SELECT name 
                       FROM sys.columns 
                       WHERE object_id = OBJECT_ID(@tabla)";
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@tabla", nombreTabla);
                conexion.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    string nombreColumna = dr["name"].ToString();
                    if (!nombreColumna.ToLower().Contains("id")&&!nombreColumna.Contains("Fecha"))
                    {
                        string nombreFormateado = FormatearNombre(nombreColumna);
                        columnas.Add(nombreFormateado);
                    }

                }
            }
            return columnas;
        }
        public string FormatearNombre(string nombre)
        {
            if (nombre.All(char.IsUpper))
            {
                return nombre;
            }
            var builder = new StringBuilder();
            foreach (char c in nombre)
            {
                if (char.IsUpper(c) && builder.Length > 0)
                {
                    builder.Append(' ');
                }
                builder.Append(c);
            }
            return builder.ToString();

        }
        public DataTable ObtenerDatos(List<string> camposResi,List<string> camposPres)
        {
            DataTable dt = new DataTable();
            using(SqlConnection conexion = new SqlConnection(Conexion.cadena))
            {
                string select = "";
                //Quito el espacio del formateo de los nombres de la columna para hacer la query
                foreach (string campo in camposResi)
                {
                    string sinEspacio = campo.Replace(" ", "");
                    if (sinEspacio == "Estado")
                    {
                        select+= "CASE WHEN r.Estado = 1 THEN 'Activo' ELSE 'Inactivo' END AS EstadoResidente, ";
                    }
                    else
                    {
 select += "r." + sinEspacio + ", ";
                    }
                       
                }
                foreach (string campo in camposPres)
                {
                    string sinEspacio = campo.Replace(" ", "");
                    if (sinEspacio == "Estado")
                    {
                        select += "CASE WHEN r.Estado = 1 THEN 'Activo' ELSE 'Inactivo' END AS EstadoPrescripcion, ";
                    }
                    else
                    {
                        select += "p." + sinEspacio + ", ";
                    }
                }
                //Elimino la ultima coma y el espacio
                if(select.EndsWith(", "))
                {
                    select = select.Substring(0, select.Length - 2);
                }
                string query= $@" SELECT {select} FROM RESIDENTE r INNER JOIN PRESCRIPCION p ON r.idResidente = p.idResidente ";
                SqlDataAdapter datos = new SqlDataAdapter(query, conexion);
                datos.Fill(dt);
            }
            return dt;
        }
    }
}
