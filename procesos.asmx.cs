using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security.Policy;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using static System.Net.Mime.MediaTypeNames;

namespace Tickets2
{
    /// <summary>
    /// Descripción breve de procesos
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]

    public class procesos : System.Web.Services.WebService
    {

        [WebMethod]
        public string HelloWorld()
        {
            return "Hola a todos";
        }

        [WebMethod]
        public List<ItemComboTipoServ> CargarServicios()
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Id", typeof(string));
            dataTable.Columns.Add("Servicio", typeof(string));
            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id, TipoServ FROM CatServicios WHERE estatus = 1";
            reader = cmd.ExecuteReader();
            DataRow row1 = dataTable.NewRow();
            row1["Id"] = (object)"";
            row1["Servicio"] = (object)"Seleccionar opcion...";
            dataTable.Rows.Add(row1);
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    DataRow row2 = dataTable.NewRow();
                    row2["Id"] = (object)reader["id"].ToString().Trim();
                    row2["Servicio"] = (object)reader["TipoServ"].ToString().Trim();
                    dataTable.Rows.Add(row2);
                }
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();

            List<ItemComboTipoServ> lista = new List<ItemComboTipoServ>();
            foreach (DataRow row in dataTable.Rows)
            {
                lista.Add(new ItemComboTipoServ
                {
                    Id = row["Id"].ToString(),
                    Nombre = row["Servicio"].ToString()
                });
            }

            return lista;
        }

        [WebMethod]
        public List<ItemComboTipoCat> CargarCategorias(string id)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Id", typeof(string));
            dataTable.Columns.Add("Servicio", typeof(string));
            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id, TipoCate FROM CatCategorias WHERE estatus = 1 AND idServ = '" + id + "'";
            reader = cmd.ExecuteReader();
            DataRow row1 = dataTable.NewRow();
            row1["Id"] = (object)"";
            row1["Servicio"] = (object)"Seleccionar opcion...";
            dataTable.Rows.Add(row1);
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    DataRow row2 = dataTable.NewRow();
                    row2["Id"] = (object)reader["id"].ToString().Trim();
                    row2["Servicio"] = (object)reader["TipoCate"].ToString().Trim();
                    dataTable.Rows.Add(row2);
                }
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();

            List<ItemComboTipoCat> lista = new List<ItemComboTipoCat>();
            foreach (DataRow row in dataTable.Rows)
            {
                lista.Add(new ItemComboTipoCat
                {
                    Id = row["Id"].ToString(),
                    Nombre = row["Servicio"].ToString()
                });
            }

            return lista;
        }

        public class ItemComboTipoServ
        {
            public string Id { get; set; }
            public string Nombre { get; set; }
        }

        public class ItemComboTipoCat
        {
            public string Id { get; set; }
            public string Nombre { get; set; }
        }

        [WebMethod]
        public int ValidaUsuario(string usu, string pass, string depto)
        {
            int val = 0;
            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT per_ID FROM Usuario WHERE usu_Usuario = '" + usu + "' AND usu_Password = '" + pass + "'";
            reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                reader.Read();
                val = reader.GetInt32(0);
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();
            return val;
        }

        public DataTable ListadoTickets(string id)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("id", typeof(string));
            dt.Columns.Add("fecha", typeof(string));
            dt.Columns.Add("atiende", typeof(string));
            dt.Columns.Add("estimada", typeof(string));
            dt.Columns.Add("estatus", typeof(string));

            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT ser_ID AS id, FORMAT(ser_FechaIngreso, 'dd/MM/yyyy') AS fecha, RTRIM(ser_Nombre_Atiende) AS atiende, FORMAT(ser_FechaEstimadaFin, 'dd/MM/yyyy') AS estimada, " +
                "(CASE sere_ID WHEN 1 THEN 'Pendiente' WHEN 2 THEN 'Asignado' WHEN 3 THEN 'Finalizado' END) AS estatus FROM Servicio WHERE per_ID_Levanto = '" + id + "' ORDER BY ser_ID DESC";
            reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    dt.Rows.Add(reader["id"].ToString(), reader["fecha"].ToString(), reader["atiende"].ToString(), reader["estimada"].ToString(), reader["estatus"].ToString());
                }
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();
            return dt;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object ObtenerListadoTickets(string id, int page, int pageSize, string filtro, int tipo)
        {
            var lista = new List<object>();
            int total = 0;

            using (SqlConnection cn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True"))
            {
                using (SqlCommand cmd = new SqlCommand("spTicketsConsulta", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@fol", Convert.ToInt32(id)); // sesión
                    cmd.Parameters.AddWithValue("@Page", page);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@filtro", filtro);
                    cmd.Parameters.AddWithValue("@tipo", tipo);

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                            total = dr.GetInt32(0);
                        dr.NextResult();
                        while (dr.Read())
                        {
                            lista.Add(new
                            {
                                Id = dr["id"].ToString(),
                                Fecha = dr["fecha"].ToString(),
                                Categoria = dr["categoria"].ToString(),
                                Servicio = dr["servicio"].ToString(),
                                Atiende = dr["atiende"].ToString(),
                                Estimada = dr["estimada"].ToString(),
                                Estado = dr["estatus"].ToString(),
                                Levanto = dr["levanto"].ToString(),
                                Tipo = dr["tipo"].ToString(),
                                FechaFin = dr["fechafin"].ToString(),
                                Incidente = dr["incidente"].ToString(),
                                Duracion = dr["diferencia"].ToString()
                            });
                        }
                    }
                }
            }
            return new { Total = total, Data = lista };
        }


        [WebMethod]
        public string GuardarTicket(string sereID, string perID, string serInc, string catS, string catC)
        {
            int fol = 0;
            string levanto = "";
            using (SqlConnection cn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True"))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT MAX(ser_ID) AS Ultimo FROM Servicio", cn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            reader.Read();
                            fol = Convert.ToInt32(reader["Ultimo"]) + 1;
                        }
                    }
                }

                string query = "INSERT INTO Servicio (ser_ID, sere_ID, per_ID_Levanto, ser_Incidente, ser_FechaIngreso, ser_FechaUltimoE, ser_DeptoQueAtiende) " +
                    "VALUES('" + fol.ToString() + "', '" + sereID + "', '" + perID + "', '" + serInc + "', getdate(), getdate(), 1)";

                SqlCommand cmnd;
                cmnd = cn.CreateCommand();
                cmnd.CommandText = query;
                cmnd.ExecuteNonQuery();
                cmnd.Dispose();

                query = "INSERT INTO ServTipoCat (ser_ID, idServ, idCate) " +
                    "VALUES('" + fol.ToString() + "', '" + catS + "', '" + catC + "')";
                cmnd = cn.CreateCommand();
                cmnd.CommandText = query;
                cmnd.ExecuteNonQuery();
                cmnd.Dispose();
            }

            levanto = UsuariosLevanto(perID);
            EnviarCorreo(fol.ToString(), levanto, serInc, perID);

            return fol.ToString();
        }

        /*[WebMethod(EnableSession = true)]
        public void SubirArchivos()
        {
            HttpContext context = HttpContext.Current;
            HttpFileCollection files = context.Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFile archivo1 = files["archivo1"];
                if (archivo1 != null && archivo1.ContentLength > 0)
                {
                    string ruta = context.Server.MapPath("~/FotosManto/");
                    string nombreFinal = Path.GetFileName(archivo1.FileName); // o usa otro nombre si lo deseas
                    archivo1.SaveAs(Path.Combine(ruta, nombreFinal));
                }
            }
            context.Response.ContentType = "application/json";
            context.Response.Write("{\"success\":true}");
        }*/

        public class ListaTickets
        {
            public string Id { get; set; }
            public string Fecha { get; set; }
            public string Categoria { get; set; }
            public string Servicio { get; set; }
            public string Atiende { get; set; }
            public string Estimada { get; set; }
            public string Estatus { get; set; }

        }

        [WebMethod]
        public List<ListaTickets> ListadoTicketsUsuario(string id)
        {
            DataTable dataTable = new DataTable();
            dataTable = ListadoTickets(id);

            List<ListaTickets> lista = new List<ListaTickets>();
            foreach (DataRow rw in dataTable.Rows)
            {
                lista.Add(new ListaTickets
                {
                    Id = rw["id"].ToString(),
                    Fecha = rw["fecha"].ToString(),
                    Atiende = rw["atiende"].ToString(),
                    Estimada = rw["estimada"].ToString(),
                    Estatus = rw["estatus"].ToString()
                });
            }
            return lista;
        }

        public class ListaTicketConsulta
        {
            public string Descripcion { get; set; }
            public string Asignado { get; set; }
            public string FechaTicket { get; set; }
            public string FechaEstimada { get; set; }
            public string FechaFin { get; set; }
            public string Duracion { get; set; }
        }

        public DataTable ListadoTicketsSelect(string id)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("descripcion", typeof(string));
            dt.Columns.Add("asignado", typeof(string));
            dt.Columns.Add("fechaticket", typeof(string));
            dt.Columns.Add("fechaestimada", typeof(string));
            dt.Columns.Add("fechafin", typeof(string));
            dt.Columns.Add("duracion", typeof(string));

            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT RTRIM(ser_Incidente) AS Descripcion, RTRIM(ser_Nombre_Atiende) AS Atiende, FORMAT(ser_FechaIngreso, 'dd/MM/yyyy HH:mm') AS Fecha, " +
                "FORMAT(ser_FechaEstimadaFin, 'dd/MM/yyyy HH:mm') AS Estimada, " +
                "(CASE sere_ID WHEN 3 THEN FORMAT(ser_FechaUltimoE, 'dd/MM/yyyy HH:mm') ELSE '' END) AS FechaFin, " +
                "(CASE sere_ID WHEN 3 THEN(CAST(DATEDIFF(DAY, ser_FechaIngreso, ser_FechaUltimoE) AS VARCHAR(10)) + ' días ' + " +
                "CAST(DATEDIFF(HOUR, ser_FechaIngreso, ser_FechaUltimoE) % 24 AS VARCHAR(10)) + ' horas ' + " +
                "CAST(DATEDIFF(MINUTE, ser_FechaIngreso, ser_FechaUltimoE) % 60 AS VARCHAR(10)) + ' minutos') ELSE '' END) AS Diferencia " +
                "FROM Servicio WHERE ser_id = '" + id + "'";
            reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    dt.Rows.Add(reader["Descripcion"].ToString(), reader["Atiende"].ToString(), reader["Fecha"].ToString(), reader["Estimada"].ToString(), reader["FechaFin"].ToString(), reader["Diferencia"].ToString());
                }
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();
            return dt;
        }

        public DataTable ListadoTicketsSelectAdm(string id)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("descripcion", typeof(string));
            dt.Columns.Add("asignado", typeof(string));
            dt.Columns.Add("fechaticket", typeof(string));
            dt.Columns.Add("fechaestimada", typeof(string));
            dt.Columns.Add("fechafin", typeof(string));
            dt.Columns.Add("duracion", typeof(string));

            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT RTRIM(ser_Incidente) AS Descripcion, RTRIM(ser_Nombre_Atiende) AS Atiende, FORMAT(ser_FechaIngreso, 'dd/MM/yyyy HH:mm') AS Fecha, " +
                "FORMAT(ser_FechaEstimadaFin, 'dd/MM/yyyy HH:mm') AS Estimada, " +
                "(CASE sere_ID WHEN 3 THEN FORMAT(ser_FechaUltimoE, 'dd/MM/yyyy HH:mm') ELSE '' END) AS FechaFin, " +
                "(CASE sere_ID WHEN 3 THEN(CAST(DATEDIFF(DAY, ser_FechaIngreso, ser_FechaUltimoE) AS VARCHAR(10)) + ' días ' + " +
                "CAST(DATEDIFF(HOUR, ser_FechaIngreso, ser_FechaUltimoE) % 24 AS VARCHAR(10)) + ' horas ' + " +
                "CAST(DATEDIFF(MINUTE, ser_FechaIngreso, ser_FechaUltimoE) % 60 AS VARCHAR(10)) + ' minutos') ELSE '' END) AS Diferencia " +
                "FROM Servicio WHERE ser_id = '" + id + "'";
            reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    //dt.Rows.Add(reader["Descripcion"].ToString(), reader["Atiende"].ToString(), reader["Fecha"].ToString(), Convert.ToDateTime(reader["Estimada"].ToString()).ToString("yyyy-MM-ddTHH:mm"),
                    //    Convert.ToDateTime(reader["FechaFin"].ToString()).ToString("yyyy-MM-ddTHH:mm"), reader["Diferencia"].ToString());
                    dt.Rows.Add(reader["Descripcion"].ToString(), reader["Atiende"].ToString(), reader["Fecha"].ToString(), reader["Estimada"].ToString(),
                        reader["FechaFin"].ToString(), reader["Diferencia"].ToString());
                }
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();
            return dt;
        }

        [WebMethod]
        public List<ListaTicketConsulta> ListadoTicketsSelectJson(string folio)
        {
            DataTable dataTable = new DataTable();
            dataTable = ListadoTicketsSelect(folio);

            List<ListaTicketConsulta> lista = new List<ListaTicketConsulta>();
            foreach (DataRow rw in dataTable.Rows)
            {
                lista.Add(new ListaTicketConsulta
                {
                    Descripcion = rw["descripcion"].ToString(),
                    Asignado = rw["asignado"].ToString(),
                    FechaTicket = rw["fechaticket"].ToString(),
                    FechaEstimada = rw["fechaestimada"].ToString(),
                    FechaFin = rw["fechafin"].ToString(),
                    Duracion = rw["duracion"].ToString()
                });
            }
            return lista;
        }

        [WebMethod]
        public List<ListaTicketConsulta> ListadoTicketsSelectJsonAdm(string folio)
        {
            DataTable dataTable = new DataTable();
            dataTable = ListadoTicketsSelectAdm(folio);

            List<ListaTicketConsulta> lista = new List<ListaTicketConsulta>();
            foreach (DataRow rw in dataTable.Rows)
            {
                lista.Add(new ListaTicketConsulta
                {
                    Descripcion = rw["descripcion"].ToString(),
                    Asignado = rw["asignado"].ToString(),
                    FechaTicket = rw["fechaticket"].ToString(),
                    FechaEstimada = rw["fechaestimada"].ToString(),
                    FechaFin = rw["fechafin"].ToString(),
                    Duracion = rw["duracion"].ToString()
                });
            }
            return lista;
        }

        public void EnviarCorreo(string folio, string reporto, string problema, string perID)
        {
            string correos = "sistemas@mrlucky.com.mx";
            //string correos = "aescamilla@mrlucky.com.mx";
            string usuarios_copia = UsuariosCopiaCorreo(perID);

            MailMessage message = new MailMessage();
            message.Subject = "Sistema de Tickets";
            message.SubjectEncoding = Encoding.UTF8;
            message.To.Add(correos);
            if (usuarios_copia != "")
            {
                message.CC.Add(usuarios_copia);
            }
            string body = BodyCorreo(folio, reporto, problema);
            message.Body = body;
            message.BodyEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;
            message.From = new MailAddress("sistemas@mrlucky.com.mx");
            SmtpClient smtpClient = new SmtpClient();
            smtpClient.Credentials = (ICredentialsByHost)new NetworkCredential("sistemas", "sisgab");
            smtpClient.Port = 587;
            smtpClient.EnableSsl = true;
            smtpClient.Host = "mail1.mrlucky.com.mx";
            try
            {
                smtpClient.Send(message);
            }
            catch (Exception ex)
            {
            }
            //smtpClient.Send(message);
        }

        public string CorreoBody(string folio, string reporto, string problema)
        {
            string body = "< !DOCTYPE html > " +
            "< html lang = 'es' > " +
            "< head > " +
              "< meta charset = 'UTF -8' > " +
              "< title > Alta de Ticket </ title > " +
            "</ head > " +
            "< body style = 'margin:0; padding:0; background-color:#f4f6f8; font-family:Arial, Helvetica, sans-serif;' > " +
              "< table width = '100 %' cellpadding = '0' cellspacing = '0' style = 'background-color:#f4f6f8; padding:20px;' > " +
                "< tr > " +
                  "< td align = 'center' > " +
                    "< table width = '600' cellpadding = '0' cellspacing = '0' style = 'background-color:#ffffff; border-radius:8px; overflow:hidden;' > " +
                  "< tr > " +
                    "< td style = 'background -color:#3f51b5; padding:20px; color:#ffffff;' > " +
                      "< h2 style = 'margin:0; font-size:20px;'> Sistema de Tickets </ h2 > " +
                      "< p style = 'margin:4px 0 0; font-size:14px;' > Notificación de Alta de Ticket</ p > " +
                    "</ td > " +
                  "</ tr > " +
                  "< tr > " +
                    "< td style = 'padding:24px; color:#333333; font-size:14px;' > " +
                      "< p > Estimado(a),</ p > " +
                      "< p > " +
                        "Se ha registrado correctamente un nuevo ticket de soporte en el sistema" +
                      "</ p > " +
                      "< table width = '100 %' cellpadding = '6' cellspacing = '0' style = 'margin-top:16px; border-collapse:collapse;' > " +
                        "< tr > " +
                          "< td style = 'font -weight:bold; width:160px;' > Número de Ticket:</ td > " +
                          "< td > " + folio + " </ td > " +
                        "</ tr > " +
                        "< tr > " +
                          "< td style = 'font -weight:bold;' > Reportado por:</ td > " +
                          "< td > " + reporto + " </ td > " +
                        "</ tr > " +
                        "< tr > " +
                          "< td style = 'font -weight:bold; vertical-align:top;' > Descripción:</ td > " +
                          "< td > " + problema + " </ td > " +
                        "</ tr > " +
                      "</ table > " +
                      "< p style = 'margin -top:24px;' > " +
                        "Para dar seguimiento al ticket, haga clic en el siguiente enlace:" +
                      "</ p > " +
                      "< p style = 'text -align:center; margin:30px 0;' > " +
                        "< a href = 'http://192.168.123.4:81/Tickets2/Tickets2/PaginaLogin.html' " +
                           "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text - decoration:none; border - radius:4px; font - weight:bold;'> " +
                          "Acceder local" +
                        "</ a >&nbsp; " +
                        "< a href = 'http://189.206.160.206:81/Tickets2/Tickets2/PaginaLogin.html' " +
                           "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text - decoration:none; border - radius:4px; font - weight:bold;'> " +
                          "Acceder Internet" +
                        "</ a > " +
                      "</ p > " +
                      "< p > " +
                        "Este correo es únicamente informativo." +
                        "Para cualquier actualización, favor de ingresar al sistema." +
                      "</ p > " +
                      "< p style = 'margin-top:30px;' > " +
                        "Atentamente,< br > " +
                        "< strong > Departamento de Sistemas, Comercializadora GAB </ strong > " +
                      "</ p > " +
                    "</ td > " +
                  "</ tr > " +
                  "< tr > " +
                    "< td style = 'background-color:#eeeeee; padding:12px; text-align:center; font-size:12px; color:#666666;' > " +
                      "Este mensaje fue generado automáticamente, favor de no responder." +
                    "</ td > " +
                  "</ tr > " +
                "</ table > " +
              "</ td > " +
            "</ tr > " +
            "</ table > " +
            "</ body > " +
            "</ html > ";
            return body;
        }

        public string UsuariosCopiaCorreo(string id)
        {
            string per_copia = "";

            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT RTRIM(per_Email) AS Email, RTRIM(per_copia) AS Copia FROM Persona WHERE per_ID = '" + id + "'";
            reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    per_copia = reader["Email"].ToString();
                    if (reader["Copia"].ToString() != "")
                        per_copia += "," + reader["Copia"].ToString();
                }
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();
            return per_copia;
        }

        public string UsuariosCorreoLevanto(string id)
        {
            string per_copia = "";

            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT RTRIM(per_Email) AS Correo FROM Persona WHERE per_ID = '" + id + "'";
            reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    per_copia = reader["Correo"].ToString();
                }
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();
            return per_copia;
        }

        public string UsuariosLevanto(string id)
        {
            string per_copia = "";

            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT CONCAT(per_Nombre, ' ', per_ApePat, ' ', per_ApeMAt) AS Levanto FROM Persona WHERE per_ID = '" + id + "'";
            reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    per_copia = reader["Levanto"].ToString();
                }
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();
            return per_copia;
        }

        public string BodyCorreo(string folio, string reporto, string problema)
        {
            string body = "<!DOCTYPE html>" +
                "<html lang = 'es'>" +
                    "<head>" +
                        "<meta charset = 'UTF-8'>" +
                        "<title> Alta de Ticket </title>" +
                    "</head>" +
                    "<body style = 'margin:0; padding:0; background-color:#f4f6f8; font-family:Arial, Helvetica, sans-serif;'>" +
                        "<table width = '100%' cellpadding = '0' cellspacing = '0' style = 'background-color:#f4f6f8; padding:20px;'>" +
                            "<tr>" +
                                "<td align = 'center'>" +
                                    "<table width = '600' cellpadding = '0' cellspacing = '0' style = 'background-color:#ffffff; border-radius:8px; overflow:hidden;'>" +
                                        "<tr>" +
                                            "<td style = 'background-color:#3f51b5; padding:20px; color:#ffffff;'>" +
                                                "<h2 style = 'margin:0; font-size:20px;' > Sistema de Tickets </h2>" +
                                                "<p style = 'margin:4px 0 0; font-size:14px;'> Notificación de Alta de Ticket</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style = 'padding:24px; color:#333333; font-size:14px;'>" +
                                                "<p> Estimado(a),</p>" +
                                                "<p>" +
                                                    "Se ha registrado correctamente un nuevo ticket de soporte en el sistema" +
                                                "</p>" +
                                                "<table width = '100%' cellpadding = '6' cellspacing = '0' style = 'margin-top:16px; border-collapse:collapse;'>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; width:160px;'> Número de Ticket:</td>" +
                                                        "<td>" + folio + "</td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold;' > Reportado por: </td>" +
                                                        "<td> " + reporto + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Descripción: </td>" +
                                                        "<td> " + problema + " </td>" +
                                                    "</tr>" +
                                                "</table>" +
                                                "<p style = 'margin-top:24px;'>" +
                                                    "Para dar seguimiento al ticket, haga clic en el siguiente enlace:" +
                                                "</p>" +
                                                "<p style = 'text-align:center; margin:30px 0;' >" +
                                                    "<a href = 'http://192.168.123.4:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder local" +
                                                    "</a> &nbsp;" +
                                                    "<a href = 'http://189.206.160.206:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder Internet" +
                                                    "</a>" +
                                                "</p>" +
                                                "<p>" +
                                                    "Este correo es únicamente informativo." +
                                                    "Para cualquier actualización, favor de ingresar al sistema." +
                                                "</p>" +
                                                "<p style = 'margin-top:30px;'>" +
                                                    "Atentamente,<br>" +
                                                    "<strong> Departamento de Sistemas, Comercializadora GAB </strong>" +
                                                "</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style = 'background-color:#eeeeee; padding:12px; text-align:center; font-size:12px; color:#666666;'>" +
                                                "Este mensaje fue generado automáticamente, favor de no responder." +
                                            "</td>" +
                                        "</tr>" +
                                    "</table>" +
                                "</td>" +
                            "</tr>" +
                        "</table>" +
                    "</body>" +
                "</html>";
            return body;
        }

        [WebMethod]
        public List<UsuarioAdmin> UsuariosAdministrador(string id)
        {
            string per_copia = "Administrador";
            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT A.adm_ID AS admin FROM Administrador A INNER JOIN Persona P ON A.per_ID = P.per_ID WHERE A.per_ID = '" + id + "' AND P.dep_ID = 1";
            reader = cmd.ExecuteReader();
            List<UsuarioAdmin> lista = new List<UsuarioAdmin>();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    lista.Add(new UsuarioAdmin
                    {
                        Admin = "Administrador"
                    });
                }
            }
            else
            {
                lista.Add(new UsuarioAdmin
                {
                    Admin = ""
                });
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();
            return lista;
        }

        public class UsuarioAdmin
        {
            public string Admin { get; set; }

        }

        public class ItemComboAdministrador
        {
            public string IdAdm { get; set; }
            public string NombreAdm { get; set; }
        }

        [WebMethod]
        public List<ItemComboAdministrador> CargarAdministradores()
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("IdAdm", typeof(string));
            dataTable.Columns.Add("NombreAdm", typeof(string));
            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT A.per_ID AS IdAdm, CONCAT(RTRIM(A.per_Nombre), ' ', RTRIM(A.per_ApePat)) AS NombreAdm " +
                "FROM Persona A " +
                "INNER JOIN Administrador B ON A.per_ID = B.per_ID " +
                "WHERE A.per_IsActivo = 1 AND A.dep_ID = 1";
            reader = cmd.ExecuteReader();
            DataRow row1 = dataTable.NewRow();
            row1["IdAdm"] = (object)"";
            row1["NombreAdm"] = (object)"Seleccionar opcion...";
            dataTable.Rows.Add(row1);
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    DataRow row2 = dataTable.NewRow();
                    row2["IdAdm"] = (object)reader["IdAdm"].ToString().Trim();
                    row2["NombreAdm"] = (object)reader["NombreAdm"].ToString().Trim();
                    dataTable.Rows.Add(row2);
                }
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();

            List<ItemComboAdministrador> lista = new List<ItemComboAdministrador>();
            foreach (DataRow row in dataTable.Rows)
            {
                lista.Add(new ItemComboAdministrador
                {
                    IdAdm = row["IdAdm"].ToString(),
                    NombreAdm = row["NombreAdm"].ToString()
                });
            }

            return lista;


        }

        [WebMethod]
        public Int32 GuardarAsignacion(string serID, string asignado, string fecha, string estado)
        {
            int fol = 0;
            string query = "";
            string levanto = "";
            string incidente = "";
            string perIDLev = "";
            using (SqlConnection cn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True"))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("select B.per_ID_Levanto As perID, CONCAT(RTRIM(A.per_Nombre), ' ', RTRIM(A.per_ApePat), ' ', RTRIM(A.per_ApeMAt)) As Levanto, " +
                    "RTRIM(ser_Incidente) AS Incidente FROM Servicio B INNER JOIN Persona A on B.per_ID_Levanto = A.per_ID where B.ser_ID = '" + serID + "'", cn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            reader.Read();
                            perIDLev = reader["perID"].ToString();
                            levanto = reader["Levanto"].ToString();
                            incidente = reader["Incidente"].ToString();
                        }
                    }
                }
                if (estado == "solicitado")
                {
                    query = "UPDATE Servicio SET ser_Nombre_Atiende = '" + asignado + "', ser_FechaEstimadaFin = '" + fecha + "', sere_ID = 2 WHERE ser_id = '" + serID + "'";
                }
                if (estado == "asignado")
                {
                    query = "UPDATE Servicio SET ser_FechaUltimoE = getdate(), sere_ID = 3 WHERE ser_id = '" + serID + "'";
                }


                SqlCommand cmnd;
                cmnd = cn.CreateCommand();
                cmnd.CommandText = query;
                cmnd.ExecuteNonQuery();
                cmnd.Dispose();
                fol = 1;
            }

            string folio = serID; //No. ticket
            string reporto = levanto; //Reporto
            string inciden = incidente; //Incidente
            string fchMov = fecha; //Fecha Estimada o FechaFin
            string atendio = asignado;

            //levanto = UsuariosLevanto(perIDLev);
            if (estado == "solicitado")
                EnviarCorreoAsignacion(folio, reporto, incidente, fecha, atendio, perIDLev);

            if (estado == "asignado")
                EnviarCorreoFinalizacion(folio, reporto, incidente, atendio, perIDLev);
            //EnviarCorreo(fol.ToString(), levanto, serInc, perID);

            return fol;
        }

        public void EnviarCorreoAsignacion(string folio, string reporto, string incidente, string fecha, string atendio, string perIDLev)
        {
            string correosSistemas = "sistemas@mrlucky.com.mx";
            string correos = UsuariosCorreoLevanto(perIDLev); ;//"aescamilla@mrlucky.com.mx";
            string usuarios_copia = UsuariosCopiaCorreo(perIDLev);

            MailMessage message = new MailMessage();
            message.Subject = "Sistema de Tickets - Asignacion";
            message.SubjectEncoding = Encoding.UTF8;
            message.To.Add(correos);
            message.CC.Add(correosSistemas);
            if (usuarios_copia != "")
            {
                message.CC.Add(usuarios_copia);
            }
            message.Bcc.Add(correosSistemas);
            string body = BodyCorreoAsignado(folio, reporto, incidente, fecha, atendio);
            message.Body = body;
            message.BodyEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;
            message.From = new MailAddress("sistemas@mrlucky.com.mx");
            SmtpClient smtpClient = new SmtpClient();
            smtpClient.Credentials = (ICredentialsByHost)new NetworkCredential("sistemas", "sisgab");
            smtpClient.Port = 587;
            smtpClient.EnableSsl = true;
            smtpClient.Host = "mail1.mrlucky.com.mx";
            smtpClient.Send(message);
        }

        public void EnviarCorreoFinalizacion(string folio, string reporto, string incidente, string atendio, string perIDLev)
        {
            string correosSistemas = "sistemas@mrlucky.com.mx";
            string correos = UsuariosCorreoLevanto(perIDLev);// "aescamilla@mrlucky.com.mx";
            string usuarios_copia = UsuariosCopiaCorreo(perIDLev);

            MailMessage message = new MailMessage();
            message.Subject = "Sistema de Tickets - Finalizacion";
            message.SubjectEncoding = Encoding.UTF8;
            message.To.Add(correos);
            message.CC.Add(correosSistemas);
            if (usuarios_copia != "")
            {
                message.CC.Add(usuarios_copia);
            }

            string body = BodyCorreoFinalizado(folio, reporto, incidente, atendio);
            message.Body = body;
            message.BodyEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;
            message.From = new MailAddress("sistemas@mrlucky.com.mx");
            SmtpClient smtpClient = new SmtpClient();
            smtpClient.Credentials = (ICredentialsByHost)new NetworkCredential("sistemas", "sisgab");
            smtpClient.Port = 587;
            smtpClient.EnableSsl = true;
            smtpClient.Host = "mail1.mrlucky.com.mx";
            smtpClient.Send(message);
        }

        public string BodyCorreoAsignado(string folio, string reporto, string problema, string fecha, string atendio)
        {
            string body = "<!DOCTYPE html>" +
                "<html lang = 'es'>" +
                    "<head>" +
                        "<meta charset = 'UTF-8'>" +
                        "<title> Alta de Ticket </title>" +
                    "</head>" +
                    "<body style = 'margin:0; padding:0; background-color:#f4f6f8; font-family:Arial, Helvetica, sans-serif;'>" +
                        "<table width = '100%' cellpadding = '0' cellspacing = '0' style = 'background-color:#f4f6f8; padding:20px;'>" +
                            "<tr>" +
                                "<td align = 'center'>" +
                                    "<table width = '600' cellpadding = '0' cellspacing = '0' style = 'background-color:#ffffff; border-radius:8px; overflow:hidden;'>" +
                                        "<tr>" +
                                            "<td style = 'background-color:#3f51b5; padding:20px; color:#ffffff;'>" +
                                                "<h2 style = 'margin:0; font-size:20px;' > Sistema de Tickets </h2>" +
                                                "<p style = 'margin:4px 0 0; font-size:14px;'> Notificación de Asignacion de Ticket</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style = 'padding:24px; color:#333333; font-size:14px;'>" +
                                                "<p> Estimado(a),</p>" +
                                                "<p>" +
                                                    "El ticket de servicio ha sido asignado" +
                                                "</p>" +
                                                "<table width = '100%' cellpadding = '6' cellspacing = '0' style = 'margin-top:16px; border-collapse:collapse;'>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; width:160px;'> Número de Ticket:</td>" +
                                                        "<td>" + folio + "</td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold;' > Reportado por: </td>" +
                                                        "<td> " + reporto + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Descripción: </td>" +
                                                        "<td> " + problema + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Fecha estimada: </td>" +
                                                        "<td> " + fecha + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Atendio: </td>" +
                                                        "<td> " + atendio + " </td>" +
                                                    "</tr>" +
                                                "</table>" +
                                                "<p style = 'margin-top:24px;'>" +
                                                    "Para dar seguimiento al ticket, haga clic en el siguiente enlace:" +
                                                "</p>" +
                                                "<p style = 'text-align:center; margin:30px 0;' >" +
                                                    "<a href = 'http://192.168.123.4:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder local" +
                                                    "</a> &nbsp;" +
                                                    "<a href = 'http://189.206.160.206:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder Internet" +
                                                    "</a>" +
                                                "</p>" +
                                                "<p>" +
                                                    "Este correo es únicamente informativo." +
                                                    "Para cualquier actualización, favor de ingresar al sistema." +
                                                "</p>" +
                                                "<p style = 'margin-top:30px;'>" +
                                                    "Atentamente,<br>" +
                                                    "<strong> Departamento de Sistemas, Comercializadora GAB </strong>" +
                                                "</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style = 'background-color:#eeeeee; padding:12px; text-align:center; font-size:12px; color:#666666;'>" +
                                                "Este mensaje fue generado automáticamente, favor de no responder." +
                                            "</td>" +
                                        "</tr>" +
                                    "</table>" +
                                "</td>" +
                            "</tr>" +
                        "</table>" +
                    "</body>" +
                "</html>";
            return body;
        }

        public string BodyCorreoFinalizado(string folio, string reporto, string problema, string atendio)
        {
            string body = "<!DOCTYPE html>" +
                "<html lang = 'es'>" +
                    "<head>" +
                        "<meta charset = 'UTF-8'>" +
                        "<title> Alta de Ticket </title>" +
                    "</head>" +
                    "<body style = 'margin:0; padding:0; background-color:#f4f6f8; font-family:Arial, Helvetica, sans-serif;'>" +
                        "<table width = '100%' cellpadding = '0' cellspacing = '0' style = 'background-color:#f4f6f8; padding:20px;'>" +
                            "<tr>" +
                                "<td align = 'center'>" +
                                    "<table width = '600' cellpadding = '0' cellspacing = '0' style = 'background-color:#ffffff; border-radius:8px; overflow:hidden;'>" +
                                        "<tr>" +
                                            "<td style = 'background-color:#3f51b5; padding:20px; color:#ffffff;'>" +
                                                "<h2 style = 'margin:0; font-size:20px;' > Sistema de Tickets </h2>" +
                                                "<p style = 'margin:4px 0 0; font-size:14px;'> Notificación de Finalizacion y Cierre de Ticket</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style = 'padding:24px; color:#333333; font-size:14px;'>" +
                                                "<p> Estimado(a),</p>" +
                                                "<p>" +
                                                    "El ticket de servicio ha sido finalizado" +
                                                "</p>" +
                                                "<table width = '100%' cellpadding = '6' cellspacing = '0' style = 'margin-top:16px; border-collapse:collapse;'>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; width:160px;'> Número de Ticket:</td>" +
                                                        "<td>" + folio + "</td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold;' > Reportado por: </td>" +
                                                        "<td> " + reporto + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Descripción: </td>" +
                                                        "<td> " + problema + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Atendio: </td>" +
                                                        "<td> " + atendio + " </td>" +
                                                    "</tr>" +
                                                "</table>" +
                                                "<p style = 'margin-top:24px;'>" +
                                                    "Toma un minuto de tu tiempo y contesta la siguiente Encuesta, es para poder brindarte un mejor Servicio" +
                                                "</p>" +
                                                "<p style = 'text-align:center; margin:30px 0;' >" +
                                                    "<a href = 'http://192.168.123.4:81/encuesta/encuesta.htm?folio=14035'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder local" +
                                                    "</a> &nbsp;" +
                                                    "<a href = 'http://189.206.160.206:81/encuesta/encuesta.htm?folio=14035'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder Internet" +
                                                    "</a>" +
                                                "</p>" +
                                                "<p>" +
                                                    "Este correo es únicamente informativo." +
                                                    "Para cualquier actualización, favor de ingresar al sistema." +
                                                "</p>" +
                                                "<p style = 'margin-top:30px;'>" +
                                                    "Atentamente,<br>" +
                                                    "<strong> Departamento de Sistemas, Comercializadora GAB </strong>" +
                                                "</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style = 'background-color:#eeeeee; padding:12px; text-align:center; font-size:12px; color:#666666;'>" +
                                                "Este mensaje fue generado automáticamente, favor de no responder." +
                                            "</td>" +
                                        "</tr>" +
                                    "</table>" +
                                "</td>" +
                            "</tr>" +
                        "</table>" +
                    "</body>" +
                "</html>";
            return body;
        }

        [WebMethod]
        public string ImagenPath(string folio)
        {
            try
            {
                string carpeta = HttpContext.Current.Server.MapPath("~/FotosManto/");
                string rutajpg = Path.Combine(carpeta, folio + ".jpg");
                string rutapng = Path.Combine(carpeta, folio + ".png");
                string rutajpeg = Path.Combine(carpeta, folio + ".jpeg");
                if (File.Exists(rutajpg))
                {
                    string rutaRelativa = "FotosManto/" + folio + ".jpg";
                    return rutaRelativa;
                }
                else if (File.Exists(rutapng))
                {
                    string rutaRelativa = "FotosManto/" + folio + ".png";
                    return rutaRelativa;
                }
                else if (File.Exists(rutapng))
                {
                    string rutaRelativa = "FotosManto/" + folio + ".png";
                    return rutaRelativa;
                }
                else
                {
                    return "no_imagen";
                }
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        [WebMethod]
        public string GuardarComentario(string folio, string comentario, string registro, string tipo)
        {
            string reg = "";
            string levanto = "";
            string incidente = "";
            string atiende = "";
            using (SqlConnection cn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True"))
            {
                cn.Open();
                string query = "INSERT INTO Comentarios (ser_ID, Comentario, per_ID, Tipo) " +
                    "VALUES('" + folio + "', '" + comentario + "', '" + registro + "', '" + tipo + "')";

                SqlCommand cmnd;
                cmnd = cn.CreateCommand();
                cmnd.CommandText = query;
                cmnd.ExecuteNonQuery();
                cmnd.Dispose();

                query = "SELECT CONCAT(RTRIM(per_Nombre), ' ', RTRIM(per_ApePat)) AS Nombre FROM Persona WHERE per_ID = '" + registro + "'";
                cmnd.CommandText = query;
                SqlDataReader reader = cmnd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    reg = reader["Nombre"].ToString();
                }
                reader.Close();
                cmnd.Dispose();

                query = "SELECT RTRIM(ser_Incidente) As Incidente, RTRIM(ser_Nombre_Atiende) AS Atiende FROM Servicio WHERE ser_ID = '" + folio + "'";
                cmnd.CommandText = query;
                reader = cmnd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    incidente = reader["Incidente"].ToString();
                    atiende = reader["Atiende"].ToString();
                }
                reader.Close();
                cmnd.Dispose();
            }
            levanto = UsuariosLevanto(registro);
            EnviarCorreoComentario(folio, levanto, incidente, atiende, registro, comentario);
            return reg;
        }

        public class ListaTicketComentario
        {
            public string Fecha { get; set; }
            public string Comentario { get; set; }
            public string Nombre { get; set; }
            public string Tipo { get; set; }
        }

        [WebMethod]
        public List<ListaTicketComentario> CargarComentarios(string folio)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Fecha", typeof(string));
            dataTable.Columns.Add("Comentario", typeof(string));
            dataTable.Columns.Add("Nombre", typeof(string));
            dataTable.Columns.Add("Tipo", typeof(string));
            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT FORMAT(A.Fecha, 'dd-MM-yyyy HH:mm') AS Fecha, A.Comentario, CONCAT(RTRIM(B.per_Nombre), ' ', RTRIM(B.per_ApePat)) AS Nombre, A.Tipo " +
                "FROM Comentarios A " +
                "INNER JOIN Persona B ON A.per_ID = B.per_ID " +
                "WHERE A.ser_ID = '" + folio + "' AND A.Estado = 1";
            reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    DataRow row2 = dataTable.NewRow();
                    row2["Fecha"] = (object)reader["Fecha"].ToString().Trim();
                    row2["Comentario"] = (object)reader["Comentario"].ToString().Trim();
                    row2["Nombre"] = (object)reader["Nombre"].ToString().Trim();
                    row2["Tipo"] = (object)reader["Tipo"].ToString().Trim();
                    dataTable.Rows.Add(row2);
                }
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();

            List<ListaTicketComentario> lista = new List<ListaTicketComentario>();
            foreach (DataRow row in dataTable.Rows)
            {
                lista.Add(new ListaTicketComentario
                {
                    Fecha = row["Fecha"].ToString(),
                    Comentario = row["Comentario"].ToString(),
                    Nombre = row["Nombre"].ToString(),
                    Tipo = row["Tipo"].ToString()
                });
            }

            return lista;


        }

        public void EnviarCorreoComentario(string folio, string reporto, string incidente, string atendio, string perIDLev, string comentario)
        {
            string correosSistemas = "sistemas@mrlucky.com.mx";
            string correos = UsuariosCorreoLevanto(perIDLev); //"aescamilla@mrlucky.com.mx";
            string usuarios_copia = UsuariosCopiaCorreo(perIDLev);

            MailMessage message = new MailMessage();
            message.Subject = "Sistema de Tickets - Comentario";
            message.SubjectEncoding = Encoding.UTF8;
            message.To.Add(correos);
            message.CC.Add(correosSistemas);
            if (usuarios_copia != "")
            {
                message.CC.Add(usuarios_copia);
            }
            message.Bcc.Add(correosSistemas);
            string body = BodyCorreoComentario(folio, reporto, incidente, atendio, comentario);
            message.Body = body;
            message.BodyEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;
            message.From = new MailAddress("sistemas@mrlucky.com.mx");
            SmtpClient smtpClient = new SmtpClient();
            smtpClient.Credentials = (ICredentialsByHost)new NetworkCredential("sistemas", "sisgab");
            smtpClient.Port = 587;
            smtpClient.EnableSsl = true;
            smtpClient.Host = "mail1.mrlucky.com.mx";
            smtpClient.Send(message);
        }

        public string BodyCorreoComentario(string folio, string reporto, string problema, string atendio, string comentario)
        {
            string body = "<!DOCTYPE html>" +
                "<html lang = 'es'>" +
                    "<head>" +
                        "<meta charset = 'UTF-8'>" +
                        "<title> Alta de Ticket </title>" +
                    "</head>" +
                    "<body style = 'margin:0; padding:0; background-color:#f4f6f8; font-family:Arial, Helvetica, sans-serif;'>" +
                        "<table width = '100%' cellpadding = '0' cellspacing = '0' style = 'background-color:#f4f6f8; padding:20px;'>" +
                            "<tr>" +
                                "<td align = 'center'>" +
                                    "<table width = '600' cellpadding = '0' cellspacing = '0' style = 'background-color:#ffffff; border-radius:8px; overflow:hidden;'>" +
                                        "<tr>" +
                                            "<td style = 'background-color:#3f51b5; padding:20px; color:#ffffff;'>" +
                                                "<h2 style = 'margin:0; font-size:20px;' > Sistema de Tickets </h2>" +
                                                "<p style = 'margin:4px 0 0; font-size:14px;'> Notificación de Comentario </p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style = 'padding:24px; color:#333333; font-size:14px;'>" +
                                                "<p> Estimado(a),</p>" +
                                                "<p>" +
                                                    "Ha recibido un nuevo comentario" +
                                                "</p>" +
                                                "<table width = '100%' cellpadding = '6' cellspacing = '0' style = 'margin-top:16px; border-collapse:collapse;'>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; width:160px;'> Número de Ticket:</td>" +
                                                        "<td>" + folio + "</td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold;' > Reportado por: </td>" +
                                                        "<td> " + reporto + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Descripción: </td>" +
                                                        "<td> " + problema + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Atendio: </td>" +
                                                        "<td> " + atendio + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Comentario: </td>" +
                                                        "<td> " + comentario + " </td>" +
                                                    "</tr>" +
                                                "</table>" +
                                                "<p style = 'margin-top:24px;'>" +
                                                    "Para dar seguimiento al ticket, haga clic en el siguiente enlace:" +
                                                "</p>" +
                                                "<p style = 'text-align:center; margin:30px 0;' >" +
                                                    "<a href = 'http://192.168.123.4:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder local" +
                                                    "</a> &nbsp;" +
                                                    "<a href = 'http://189.206.160.206:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder Internet" +
                                                    "</a>" +
                                                "</p>" +
                                                "<p>" +
                                                    "Este correo es únicamente informativo." +
                                                    "Para cualquier actualización, favor de ingresar al sistema." +
                                                "</p>" +
                                                "<p style = 'margin-top:30px;'>" +
                                                    "Atentamente,<br>" +
                                                    "<strong> Departamento de Sistemas, Comercializadora GAB </strong>" +
                                                "</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style = 'background-color:#eeeeee; padding:12px; text-align:center; font-size:12px; color:#666666;'>" +
                                                "Este mensaje fue generado automáticamente, favor de no responder." +
                                            "</td>" +
                                        "</tr>" +
                                    "</table>" +
                                "</td>" +
                            "</tr>" +
                        "</table>" +
                    "</body>" +
                "</html>";
            return body;
        }

        [WebMethod]
        public int ConteoAsignadosSolicitados(int tipo, int per, string adm, int depto)
        {
            int conteo = 0;
            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            if (adm == "Administrador")
                cmd.CommandText = "SELECT COUNT(*) AS Total FROM Servicio A WHERE sere_ID = '" + tipo + "' AND ser_DeptoQueAtiende = '" + depto + "'";
            else
                cmd.CommandText = "SELECT COUNT(*) AS Total FROM Servicio A WHERE sere_ID = '" + tipo + "' AND per_ID_Levanto = '" + per + "' AND ser_DeptoQueAtiende = '" + depto + "'";
            reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                reader.Read();
                conteo = Convert.ToInt32(reader["Total"].ToString());
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();
            return conteo;
        }

        //-- Mantenimiento  --//

        [WebMethod]
        public List<ItemComboAreas> CargarAreas()
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Id", typeof(string));
            dataTable.Columns.Add("Nombre", typeof(string));
            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=GAB_Irapuato;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "select distinct area_equipo from tb_man_cat_equipos where area_equipo != '                    '";
            reader = cmd.ExecuteReader();
            DataRow row1 = dataTable.NewRow();
            row1["Id"] = (object)"";
            row1["Nombre"] = (object)"Seleccionar opcion...";
            dataTable.Rows.Add(row1);
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    DataRow row2 = dataTable.NewRow();
                    row2["Id"] = (object)reader["area_equipo"].ToString().Trim();
                    row2["Nombre"] = (object)reader["area_equipo"].ToString().Trim();
                    dataTable.Rows.Add(row2);
                }
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();

            List<ItemComboAreas> lista = new List<ItemComboAreas>();
            foreach (DataRow row in dataTable.Rows)
            {
                lista.Add(new ItemComboAreas
                {
                    Id = row["Id"].ToString(),
                    Nombre = row["Nombre"].ToString()
                });
            }

            return lista;
        }

        [WebMethod]
        public List<ItemComboEquipos> CargarEquipos(string area)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Id", typeof(string));
            dataTable.Columns.Add("Nombre", typeof(string));
            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=GAB_Irapuato;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "select nom_equipo from tb_man_cat_equipos where (area_equipo ='" + area + "') ORDER BY nom_equipo";
            reader = cmd.ExecuteReader();
            DataRow row1 = dataTable.NewRow();
            row1["Id"] = (object)"";
            row1["Nombre"] = (object)"Seleccionar opcion...";
            dataTable.Rows.Add(row1);
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    DataRow row2 = dataTable.NewRow();
                    row2["Id"] = (object)reader["nom_equipo"].ToString().Trim();
                    row2["Nombre"] = (object)reader["nom_equipo"].ToString().Trim();
                    dataTable.Rows.Add(row2);
                }
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();

            List<ItemComboEquipos> lista = new List<ItemComboEquipos>();
            foreach (DataRow row in dataTable.Rows)
            {
                lista.Add(new ItemComboEquipos
                {
                    Id = row["Id"].ToString(),
                    Nombre = row["Nombre"].ToString()
                });
            }

            return lista;
        }

        public class ItemComboAreas
        {
            public string Id { get; set; }
            public string Nombre { get; set; }
        }

        public class ItemComboEquipos
        {
            public string Id { get; set; }
            public string Nombre { get; set; }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object ObtenerListadoTicketsManto(string id, int page, int pageSize, string filtro, int tipo)
        {
            var lista = new List<object>();
            int total = 0;

            using (SqlConnection cn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True"))
            {
                using (SqlCommand cmd = new SqlCommand("spTicketsConsultaManto", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@fol", Convert.ToInt32(id)); // sesión
                    cmd.Parameters.AddWithValue("@Page", page);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@filtro", filtro);
                    cmd.Parameters.AddWithValue("@tipo", tipo);

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                            total = dr.GetInt32(0);
                        dr.NextResult();
                        while (dr.Read())
                        {
                            lista.Add(new
                            {
                                Id = dr["id"].ToString(),
                                Fecha = dr["fecha"].ToString(),
                                Area = dr["area"].ToString(),
                                Equipo = dr["equipo"].ToString(),
                                Atiende = dr["atiende"].ToString(),
                                Estimada = dr["estimada"].ToString(),
                                Estado = dr["estatus"].ToString(),
                                Levanto = dr["levanto"].ToString(),
                                Tipo = dr["tipo"].ToString(),
                                FechaFin = dr["fechafin"].ToString(),
                                Incidente = dr["incidente"].ToString(),
                                Duracion = dr["diferencia"].ToString()
                            });
                        }
                    }
                }
            }
            return new { Total = total, Data = lista };
        }

        [WebMethod]
        public string GuardarTicketManto(string sereID, string perID, string serInc, string catS, string catC)
        {
            int fol = 0;
            string levanto = "";
            using (SqlConnection cn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True"))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT MAX(ser_ID) AS Ultimo FROM Servicio", cn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            reader.Read();
                            fol = Convert.ToInt32(reader["Ultimo"]) + 1;
                        }
                    }
                }

                string query = "INSERT INTO Servicio (ser_ID, sere_ID, per_ID_Levanto, ser_Incidente, ser_FechaIngreso, ser_FechaUltimoE, ser_DeptoQueAtiende, ser_Area, ser_Equipo) " +
                    "VALUES('" + fol.ToString() + "', '" + sereID + "', '" + perID + "', '" + serInc + "', getdate(), getdate(), 5, '" + catS + "', '" + catC + "')";

                SqlCommand cmnd;
                cmnd = cn.CreateCommand();
                cmnd.CommandText = query;
                cmnd.ExecuteNonQuery();
                cmnd.Dispose();
            }

            levanto = UsuariosLevanto(perID);
            EnviarCorreoManto(fol.ToString(), levanto, serInc, perID);

            return fol.ToString();
        }

        public void EnviarCorreoManto(string folio, string reporto, string problema, string perID)
        {
            string correos = "aldosoto@mrlucky.com.mx, mantenimiento@mrlucky.com.mx";
            //string correos = "aescamilla@mrlucky.com.mx";
            string usuarios_copia = UsuariosCopiaCorreoManto(perID);

            MailMessage message = new MailMessage();
            message.Subject = "Sistema de Tickets";
            message.SubjectEncoding = Encoding.UTF8;
            message.To.Add(correos);
            if (usuarios_copia != "")
            {
                message.CC.Add(usuarios_copia.Replace(",", ";"));
            }
            string body = BodyCorreoManto(folio, reporto, problema);
            message.Body = body;
            message.BodyEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;
            message.From = new MailAddress("sistemas@mrlucky.com.mx");
            SmtpClient smtpClient = new SmtpClient();
            smtpClient.Credentials = (ICredentialsByHost)new NetworkCredential("sistemas", "sisgab");
            smtpClient.Port = 587;
            smtpClient.EnableSsl = true;
            smtpClient.Host = "mail1.mrlucky.com.mx";
            smtpClient.Send(message);
        }

        public string UsuariosCopiaCorreoManto(string id)
        {
            string per_copia = "";

            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT RTRIM(per_Email) AS Email, RTRIM(per_copia) AS Copia FROM Persona WHERE per_ID = '" + id + "'";
            reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    per_copia = reader["Email"].ToString();
                    if (reader["Copia"].ToString() != "")
                        per_copia += "," + reader["Copia"].ToString();
                }
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();
            return per_copia;
        }

        public string BodyCorreoManto(string folio, string reporto, string problema)
        {
            string body = "<!DOCTYPE html>" +
                "<html lang = 'es'>" +
                    "<head>" +
                        "<meta charset = 'UTF-8'>" +
                        "<title> Alta de Ticket </title>" +
                    "</head>" +
                    "<body style = 'margin:0; padding:0; background-color:#f4f6f8; font-family:Arial, Helvetica, sans-serif;'>" +
                        "<table width = '100%' cellpadding = '0' cellspacing = '0' style = 'background-color:#f4f6f8; padding:20px;'>" +
                            "<tr>" +
                                "<td align = 'center'>" +
                                    "<table width = '600' cellpadding = '0' cellspacing = '0' style = 'background-color:#ffffff; border-radius:8px; overflow:hidden;'>" +
                                        "<tr>" +
                                            "<td style = 'background-color:#3f51b5; padding:20px; color:#ffffff;'>" +
                                                "<h2 style = 'margin:0; font-size:20px;' > Sistema de Tickets de Mantenimiento </h2>" +
                                                "<p style = 'margin:4px 0 0; font-size:14px;'> Notificación de Alta de Ticket</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style = 'padding:24px; color:#333333; font-size:14px;'>" +
                                                "<p> Estimado(a),</p>" +
                                                "<p>" +
                                                    "Se ha registrado correctamente un nuevo ticket de servicio de mantenimiento" +
                                                "</p>" +
                                                "<table width = '100%' cellpadding = '6' cellspacing = '0' style = 'margin-top:16px; border-collapse:collapse;'>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; width:160px;'> Número de Ticket:</td>" +
                                                        "<td>" + folio + "</td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold;' > Reportado por: </td>" +
                                                        "<td> " + reporto + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Descripción: </td>" +
                                                        "<td> " + problema + " </td>" +
                                                    "</tr>" +
                                                "</table>" +
                                                "<p style = 'margin-top:24px;'>" +
                                                    "Para dar seguimiento al ticket, haga clic en el siguiente enlace:" +
                                                "</p>" +
                                                "<p style = 'text-align:center; margin:30px 0;' >" +
                                                    "<a href = 'http://192.168.123.4:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder local" +
                                                    "</a> &nbsp;" +
                                                    "<a href = 'http://189.206.160.206:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder Internet" +
                                                    "</a>" +
                                                "</p>" +
                                                "<p>" +
                                                    "Este correo es únicamente informativo." +
                                                    "Para cualquier actualización, favor de ingresar al sistema." +
                                                "</p>" +
                                                "<p style = 'margin-top:30px;'>" +
                                                    "Atentamente,<br>" +
                                                    "<strong> Departamento de Sistemas, Comercializadora GAB </strong>" +
                                                "</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style = 'background-color:#eeeeee; padding:12px; text-align:center; font-size:12px; color:#666666;'>" +
                                                "Este mensaje fue generado automáticamente, favor de no responder." +
                                            "</td>" +
                                        "</tr>" +
                                    "</table>" +
                                "</td>" +
                            "</tr>" +
                        "</table>" +
                    "</body>" +
                "</html>";
            return body;
        }

        [WebMethod]
        public List<UsuarioAdmin> UsuariosAdministradorManto(string id)
        {
            string per_copia = "Administrador";
            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT A.adm_ID AS admin FROM Administrador A INNER JOIN Persona P ON A.per_ID = P.per_ID WHERE A.per_ID = '" + id + "' AND P.dep_ID = 5";
            reader = cmd.ExecuteReader();
            List<UsuarioAdmin> lista = new List<UsuarioAdmin>();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    lista.Add(new UsuarioAdmin
                    {
                        Admin = "Administrador"
                    });
                }
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();
            return lista;
        }

        public class ItemComboAdministradorManto
        {
            public string IdAdm { get; set; }
            public string NombreAdm { get; set; }
        }

        [WebMethod]
        public List<ItemComboAdministrador> CargarAdministradoresManto()
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("IdAdm", typeof(string));
            dataTable.Columns.Add("NombreAdm", typeof(string));
            SqlConnection conn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=GAB_Irapuato;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True");
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "select RTRIM(nom_empleado) as NombreAdm from tb_man_cat_empleado where estatus_empleado = 'A' ORDER BY nom_empleado";
            reader = cmd.ExecuteReader();
            /*DataRow row1 = dataTable.NewRow();
            row1["IdAdm"] = (object)"";
            row1["NombreAdm"] = (object)"Seleccionar opcion...";
            dataTable.Rows.Add(row1);*/
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    DataRow row2 = dataTable.NewRow();
                    row2["IdAdm"] = (object)reader["NombreAdm"].ToString().Trim();
                    row2["NombreAdm"] = (object)reader["NombreAdm"].ToString().Trim();
                    dataTable.Rows.Add(row2);
                }
            }
            reader.Close();
            reader.Dispose();
            cmd.Dispose();
            conn.Close();

            List<ItemComboAdministrador> lista = new List<ItemComboAdministrador>();
            foreach (DataRow row in dataTable.Rows)
            {
                lista.Add(new ItemComboAdministrador
                {
                    IdAdm = row["IdAdm"].ToString(),
                    NombreAdm = row["NombreAdm"].ToString()
                });
            }

            return lista;


        }

        [WebMethod]
        public Int32 GuardarAsignacionManto(string serID, string asignado, string fecha, string estado)
        {
            int fol = 0;
            string query = "";
            string levanto = "";
            string incidente = "";
            string perIDLev = "";
            using (SqlConnection cn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True"))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("select B.per_ID_Levanto As perID, CONCAT(RTRIM(A.per_Nombre), ' ', RTRIM(A.per_ApePat), ' ', RTRIM(A.per_ApeMAt)) As Levanto, " +
                    "RTRIM(ser_Incidente) AS Incidente FROM Servicio B INNER JOIN Persona A on B.per_ID_Levanto = A.per_ID where B.ser_ID = '" + serID + "'", cn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            reader.Read();
                            perIDLev = reader["perID"].ToString();
                            levanto = reader["Levanto"].ToString();
                            incidente = reader["Incidente"].ToString();
                        }
                    }
                }
                if (estado == "solicitado")
                {
                    query = "UPDATE Servicio SET ser_Nombre_Atiende = '" + asignado + "', ser_FechaEstimadaFin = '" + fecha + "', sere_ID = 2 WHERE ser_id = '" + serID + "'";
                }
                if (estado == "asignado")
                {
                    query = "UPDATE Servicio SET ser_FechaUltimoE = getdate(), sere_ID = 3 WHERE ser_id = '" + serID + "'";
                }


                SqlCommand cmnd;
                cmnd = cn.CreateCommand();
                cmnd.CommandText = query;
                cmnd.ExecuteNonQuery();
                cmnd.Dispose();
                fol = 1;
            }

            string folio = serID; //No. ticket
            string reporto = levanto; //Reporto
            string inciden = incidente; //Incidente
            string fchMov = fecha; //Fecha Estimada o FechaFin
            string atendio = asignado;

            //levanto = UsuariosLevanto(perIDLev);
            if (estado == "solicitado")
                EnviarCorreoAsignacionManto(folio, reporto, incidente, fecha, atendio, perIDLev);

            if (estado == "asignado")
                EnviarCorreoFinalizacionManto(folio, reporto, incidente, atendio, perIDLev);
            //EnviarCorreo(fol.ToString(), levanto, serInc, perID);

            return fol;
        }

        public void EnviarCorreoAsignacionManto(string folio, string reporto, string incidente, string fecha, string atendio, string perIDLev)
        {
            string correosSistemas = "aldosoto@mrlucky.com.mx; mantenimiento@mrlucky.com.mx";
            string correos = UsuariosCorreoLevanto(perIDLev);
            string usuarios_copia = UsuariosCopiaCorreo(perIDLev);

            MailMessage message = new MailMessage();
            message.Subject = "Sistema de Tickets - Asignacion";
            message.SubjectEncoding = Encoding.UTF8;
            message.To.Add(correos);
            if (usuarios_copia != "")
            {
                if (usuarios_copia.Contains(","))
                    message.CC.Add(usuarios_copia.Replace(",", ";"));
                else
                    message.CC.Add(usuarios_copia);
            }
            message.Bcc.Add(correosSistemas);
            string body = BodyCorreoAsignadoManto(folio, reporto, incidente, fecha, atendio);
            message.Body = body;
            message.BodyEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;
            message.From = new MailAddress("sistemas@mrlucky.com.mx");
            SmtpClient smtpClient = new SmtpClient();
            smtpClient.Credentials = (ICredentialsByHost)new NetworkCredential("sistemas", "sisgab");
            smtpClient.Port = 587;
            smtpClient.EnableSsl = true;
            smtpClient.Host = "mail1.mrlucky.com.mx";
            smtpClient.Send(message);
        }

        public string BodyCorreoAsignadoManto(string folio, string reporto, string problema, string fecha, string atendio)
        {
            string body = "<!DOCTYPE html>" +
                "<html lang = 'es'>" +
                    "<head>" +
                        "<meta charset = 'UTF-8'>" +
                        "<title> Alta de Ticket </title>" +
                    "</head>" +
                    "<body style = 'margin:0; padding:0; background-color:#f4f6f8; font-family:Arial, Helvetica, sans-serif;'>" +
                        "<table width = '100%' cellpadding = '0' cellspacing = '0' style = 'background-color:#f4f6f8; padding:20px;'>" +
                            "<tr>" +
                                "<td align = 'center'>" +
                                    "<table width = '600' cellpadding = '0' cellspacing = '0' style = 'background-color:#ffffff; border-radius:8px; overflow:hidden;'>" +
                                        "<tr>" +
                                            "<td style = 'background-color:#3f51b5; padding:20px; color:#ffffff;'>" +
                                                "<h2 style = 'margin:0; font-size:20px;' > Sistema de Tickets de Mantenimiento</h2>" +
                                                "<p style = 'margin:4px 0 0; font-size:14px;'> Notificación de Asignacion de Ticket</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style = 'padding:24px; color:#333333; font-size:14px;'>" +
                                                "<p> Estimado(a),</p>" +
                                                "<p>" +
                                                    "El ticket de servicio ha sido asignado" +
                                                "</p>" +
                                                "<table width = '100%' cellpadding = '6' cellspacing = '0' style = 'margin-top:16px; border-collapse:collapse;'>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; width:160px;'> Número de Ticket:</td>" +
                                                        "<td>" + folio + "</td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold;' > Reportado por: </td>" +
                                                        "<td> " + reporto + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Descripción: </td>" +
                                                        "<td> " + problema + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Fecha estimada: </td>" +
                                                        "<td> " + fecha + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Atendio: </td>" +
                                                        "<td> " + atendio + " </td>" +
                                                    "</tr>" +
                                                "</table>" +
                                                "<p style = 'margin-top:24px;'>" +
                                                    "Para dar seguimiento al ticket, haga clic en el siguiente enlace:" +
                                                "</p>" +
                                                "<p style = 'text-align:center; margin:30px 0;' >" +
                                                    "<a href = 'http://192.168.123.4:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder local" +
                                                    "</a> &nbsp;" +
                                                    "<a href = 'http://189.206.160.206:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder Internet" +
                                                    "</a>" +
                                                "</p>" +
                                                "<p>" +
                                                    "Este correo es únicamente informativo." +
                                                    "Para cualquier actualización, favor de ingresar al sistema." +
                                                "</p>" +
                                                "<p style = 'margin-top:30px;'>" +
                                                    "Atentamente,<br>" +
                                                    "<strong> Departamento de Sistemas, Comercializadora GAB </strong>" +
                                                "</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style = 'background-color:#eeeeee; padding:12px; text-align:center; font-size:12px; color:#666666;'>" +
                                                "Este mensaje fue generado automáticamente, favor de no responder." +
                                            "</td>" +
                                        "</tr>" +
                                    "</table>" +
                                "</td>" +
                            "</tr>" +
                        "</table>" +
                    "</body>" +
                "</html>";
            return body;
        }

        public void EnviarCorreoFinalizacionManto(string folio, string reporto, string incidente, string atendio, string perIDLev)
        {
            string correosSistemas = "aldosoto@mrlucky.com.mx; mantenimiento@mrlucky.com.mx";
            string correos = UsuariosCorreoLevanto(perIDLev);
            string usuarios_copia = UsuariosCopiaCorreo(perIDLev);

            MailMessage message = new MailMessage();
            message.Subject = "Sistema de Tickets - Finalizacion";
            message.SubjectEncoding = Encoding.UTF8;
            message.To.Add(correos);
            if (usuarios_copia != "")
            {
                message.CC.Add(usuarios_copia.Replace(",", ";"));
            }
            message.Bcc.Add(correosSistemas);
            string body = BodyCorreoFinalizadoManto(folio, reporto, incidente, atendio);
            message.Body = body;
            message.BodyEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;
            message.From = new MailAddress("sistemas@mrlucky.com.mx");
            SmtpClient smtpClient = new SmtpClient();
            smtpClient.Credentials = (ICredentialsByHost)new NetworkCredential("sistemas", "sisgab");
            smtpClient.Port = 587;
            smtpClient.EnableSsl = true;
            smtpClient.Host = "mail1.mrlucky.com.mx";
            smtpClient.Send(message);
        }

        public string BodyCorreoFinalizadoManto(string folio, string reporto, string problema, string atendio)
        {
            string body = "<!DOCTYPE html>" +
                "<html lang = 'es'>" +
                    "<head>" +
                        "<meta charset = 'UTF-8'>" +
                        "<title> Alta de Ticket </title>" +
                    "</head>" +
                    "<body style = 'margin:0; padding:0; background-color:#f4f6f8; font-family:Arial, Helvetica, sans-serif;'>" +
                        "<table width = '100%' cellpadding = '0' cellspacing = '0' style = 'background-color:#f4f6f8; padding:20px;'>" +
                            "<tr>" +
                                "<td align = 'center'>" +
                                    "<table width = '600' cellpadding = '0' cellspacing = '0' style = 'background-color:#ffffff; border-radius:8px; overflow:hidden;'>" +
                                        "<tr>" +
                                            "<td style = 'background-color:#3f51b5; padding:20px; color:#ffffff;'>" +
                                                "<h2 style = 'margin:0; font-size:20px;' > Sistema de Tickets </h2>" +
                                                "<p style = 'margin:4px 0 0; font-size:14px;'> Notificación de Finalizacion y Cierre de Ticket de Mantenimiento</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style = 'padding:24px; color:#333333; font-size:14px;'>" +
                                                "<p> Estimado(a),</p>" +
                                                "<p>" +
                                                    "El ticket de servicio ha sido finalizado" +
                                                "</p>" +
                                                "<table width = '100%' cellpadding = '6' cellspacing = '0' style = 'margin-top:16px; border-collapse:collapse;'>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; width:160px;'> Número de Ticket:</td>" +
                                                        "<td>" + folio + "</td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold;' > Reportado por: </td>" +
                                                        "<td> " + reporto + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Descripción: </td>" +
                                                        "<td> " + problema + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Atendio: </td>" +
                                                        "<td> " + atendio + " </td>" +
                                                    "</tr>" +
                                                "</table>" +
                                                "<p style = 'margin-top:24px;'>" +
                                                    "Toma un minuto de tu tiempo y contesta la siguiente Encuesta, es para poder brindarte un mejor Servicio" +
                                                "</p>" +
                                                "<p style = 'text-align:center; margin:30px 0;' >" +
                                                    "<a href = 'http://192.168.123.4:81/encuesta/encuesta.htm?folio=14035'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder local" +
                                                    "</a> &nbsp;" +
                                                    "<a href = 'http://189.206.160.206:81/encuesta/encuesta.htm?folio=14035'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder Internet" +
                                                    "</a>" +
                                                "</p>" +
                                                "<p>" +
                                                    "Este correo es únicamente informativo." +
                                                    "Para cualquier actualización, favor de ingresar al sistema." +
                                                "</p>" +
                                                "<p style = 'margin-top:30px;'>" +
                                                    "Atentamente,<br>" +
                                                    "<strong> Departamento de Sistemas, Comercializadora GAB </strong>" +
                                                "</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style = 'background-color:#eeeeee; padding:12px; text-align:center; font-size:12px; color:#666666;'>" +
                                                "Este mensaje fue generado automáticamente, favor de no responder." +
                                            "</td>" +
                                        "</tr>" +
                                    "</table>" +
                                "</td>" +
                            "</tr>" +
                        "</table>" +
                    "</body>" +
                "</html>";
            return body;
        }

        [WebMethod(EnableSession = true)]
        public void SubirArchivosFinal()
        {
            HttpContext context = HttpContext.Current;
            HttpFileCollection files = context.Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFile archivo1 = files["archivo1"];
                if (archivo1 != null && archivo1.ContentLength > 0)
                {
                    string ruta = context.Server.MapPath("~/FotosManto/Finalizado");
                    string nombreFinal = Path.GetFileName(archivo1.FileName); // o usa otro nombre si lo deseas
                    archivo1.SaveAs(Path.Combine(ruta, nombreFinal));
                }
            }
            context.Response.ContentType = "application/json";
            context.Response.Write("{\"success\":true}");
        }

        [WebMethod]
        public string ImagenPathFin(string folio)
        {
            try
            {
                string carpeta = HttpContext.Current.Server.MapPath("~/FotosManto/Finalizado");
                string rutajpg = Path.Combine(carpeta, folio + ".jpg");
                string rutapng = Path.Combine(carpeta, folio + ".png");
                string rutajpeg = Path.Combine(carpeta, folio + ".jpeg");
                if (File.Exists(rutajpg))
                {
                    string rutaRelativa = "FotosManto/Finalizado/" + folio + ".jpg";
                    return rutaRelativa;
                }
                else if (File.Exists(rutapng))
                {
                    string rutaRelativa = "FotosManto/Finalizado/" + folio + ".png";
                    return rutaRelativa;
                }
                else if (File.Exists(rutapng))
                {
                    string rutaRelativa = "FotosManto/Finalizado/" + folio + ".png";
                    return rutaRelativa;
                }
                else
                {
                    return "no_imagen";
                }
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public void EnviarCorreoComentarioManto(string folio, string reporto, string incidente, string atendio, string perIDLev, string comentario)
        {
            string correosSistemas = "aldosoto@mrlucky.com.mx; mantenimiento@mrlucky.com.mx";
            string correos = UsuariosCorreoLevanto(perIDLev); //"aescamilla@mrlucky.com.mx";
            string usuarios_copia = UsuariosCopiaCorreo(perIDLev);

            MailMessage message = new MailMessage();
            message.Subject = "Sistema de Tickets - Comentario";
            message.SubjectEncoding = Encoding.UTF8;
            message.To.Add(correos);
            message.CC.Add(correosSistemas);
            if (usuarios_copia != "")
            {
                message.CC.Add(usuarios_copia);
            }
            //message.Bcc.Add(correosSistemas);
            string body = BodyCorreoComentarioManto(folio, reporto, incidente, atendio, comentario);
            message.Body = body;
            message.BodyEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;
            message.From = new MailAddress("sistemas@mrlucky.com.mx");
            SmtpClient smtpClient = new SmtpClient();
            smtpClient.Credentials = (ICredentialsByHost)new NetworkCredential("sistemas", "sisgab");
            smtpClient.Port = 587;
            smtpClient.EnableSsl = true;
            smtpClient.Host = "mail1.mrlucky.com.mx";
            smtpClient.Send(message);
        }

        public string BodyCorreoComentarioManto(string folio, string reporto, string problema, string atendio, string comentario)
        {
            string body = "<!DOCTYPE html>" +
                "<html lang = 'es'>" +
                    "<head>" +
                        "<meta charset = 'UTF-8'>" +
                        "<title> Alta de Ticket </title>" +
                    "</head>" +
                    "<body style = 'margin:0; padding:0; background-color:#f4f6f8; font-family:Arial, Helvetica, sans-serif;'>" +
                        "<table width = '100%' cellpadding = '0' cellspacing = '0' style = 'background-color:#f4f6f8; padding:20px;'>" +
                            "<tr>" +
                                "<td align = 'center'>" +
                                    "<table width = '600' cellpadding = '0' cellspacing = '0' style = 'background-color:#ffffff; border-radius:8px; overflow:hidden;'>" +
                                        "<tr>" +
                                            "<td style = 'background-color:#3f51b5; padding:20px; color:#ffffff;'>" +
                                                "<h2 style = 'margin:0; font-size:20px;' > Sistema de Tickets </h2>" +
                                                "<p style = 'margin:4px 0 0; font-size:14px;'> Notificación de Comentario </p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style = 'padding:24px; color:#333333; font-size:14px;'>" +
                                                "<p> Estimado(a),</p>" +
                                                "<p>" +
                                                    "Ha recibido un nuevo comentario" +
                                                "</p>" +
                                                "<table width = '100%' cellpadding = '6' cellspacing = '0' style = 'margin-top:16px; border-collapse:collapse;'>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; width:160px;'> Número de Ticket:</td>" +
                                                        "<td>" + folio + "</td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold;' > Reportado por: </td>" +
                                                        "<td> " + reporto + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Descripción: </td>" +
                                                        "<td> " + problema + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Atendio: </td>" +
                                                        "<td> " + atendio + " </td>" +
                                                    "</tr>" +
                                                    "<tr>" +
                                                        "<td style = 'font-weight:bold; vertical-align:top;'> Comentario: </td>" +
                                                        "<td> " + comentario + " </td>" +
                                                    "</tr>" +
                                                "</table>" +
                                                "<p style = 'margin-top:24px;'>" +
                                                    "Para dar seguimiento al ticket, haga clic en el siguiente enlace:" +
                                                "</p>" +
                                                "<p style = 'text-align:center; margin:30px 0;' >" +
                                                    "<a href = 'http://192.168.123.4:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder local" +
                                                    "</a> &nbsp;" +
                                                    "<a href = 'http://189.206.160.206:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder Internet" +
                                                    "</a>" +
                                                "</p>" +
                                                "<p>" +
                                                    "Este correo es únicamente informativo." +
                                                    "Para cualquier actualización, favor de ingresar al sistema." +
                                                "</p>" +
                                                "<p style = 'margin-top:30px;'>" +
                                                    "Atentamente,<br>" +
                                                    "<strong> Departamento de Sistemas, Comercializadora GAB </strong>" +
                                                "</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style = 'background-color:#eeeeee; padding:12px; text-align:center; font-size:12px; color:#666666;'>" +
                                                "Este mensaje fue generado automáticamente, favor de no responder." +
                                            "</td>" +
                                        "</tr>" +
                                    "</table>" +
                                "</td>" +
                            "</tr>" +
                        "</table>" +
                    "</body>" +
                "</html>";
            return body;
        }

        [WebMethod]
        public string GuardarComentarioManto(string folio, string comentario, string registro, string tipo)
        {
            string reg = "";
            string levanto = "";
            string incidente = "";
            string atiende = "";
            using (SqlConnection cn = new SqlConnection("Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True"))
            {
                cn.Open();
                string query = "INSERT INTO Comentarios (ser_ID, Comentario, per_ID, Tipo) " +
                    "VALUES('" + folio + "', '" + comentario + "', '" + registro + "', '" + tipo + "')";

                SqlCommand cmnd;
                cmnd = cn.CreateCommand();
                cmnd.CommandText = query;
                cmnd.ExecuteNonQuery();
                cmnd.Dispose();

                query = "SELECT CONCAT(RTRIM(per_Nombre), ' ', RTRIM(per_ApePat)) AS Nombre FROM Persona WHERE per_ID = '" + registro + "'";
                cmnd.CommandText = query;
                SqlDataReader reader = cmnd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    reg = reader["Nombre"].ToString();
                }
                reader.Close();
                cmnd.Dispose();

                query = "SELECT RTRIM(ser_Incidente) As Incidente, RTRIM(ser_Nombre_Atiende) AS Atiende FROM Servicio WHERE ser_ID = '" + folio + "'";
                cmnd.CommandText = query;
                reader = cmnd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    incidente = reader["Incidente"].ToString();
                    atiende = reader["Atiende"].ToString();
                }
                reader.Close();
                cmnd.Dispose();
            }
            levanto = UsuariosLevanto(registro);
            EnviarCorreoComentarioManto(folio, levanto, incidente, atiende, registro, comentario);
            return reg;
        }
    }
}
