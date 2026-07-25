using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services.Protocols;
using System.Runtime.InteropServices;


namespace Tickets2
{
    /// <summary>
    /// Descripción breve de Procesos
    /// </summary>
    public class Procesos : IHttpHandler
    {
        private string cadena = "Data Source= 192.168.123.6,1433;Initial Catalog=Tickets2;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True";
        private string cadenaGab = "Data Source= 192.168.123.6,1433;Initial Catalog=GAB_Irapuato;Connect Timeout=130;User ID=sa; Password = Gabira2026$; MultipleActiveResultSets=True";

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            string accion = context.Request["accion"];
            //context.Response.Write("Hola a todos");
            try
            {
                switch (accion)
                {
                    case "CargarServicio":
                        CargarServicios(context);
                        break;
                    case "CargarCategorias":
                        CargarCategorias(context);
                        break;
                    case "ObtenerListadoTickets":
                        ObtenerListadoTickets(context);
                        break;
                    case "GuardarTicket":
                        GuardarTicket(context);
                        break;
                    case "ListadoTicketsSelectJson":
                        ListadoTicketsSelectJson(context);
                        break;
                    case "ImagenPath":
                        ImagenPath(context);
                        break;
                    case "GuardarComentario":
                        GuardarComentario(context);
                        break;
                    case "CargarComentarios":
                        CargarComentarios(context);
                        break;
                    case "ConteoAsignadosSolicitados":
                        ConteoAsignadosSolicitados(context);
                        break;
                    case "UsuariosAdministrador":
                        UsuariosAdministrador(context);
                        break;
                    case "CargarAdministradores":
                        CargarAdministradores(context);
                        break;
                    case "ListadoTicketsSelectJsonAdm":
                        ListadoTicketsSelectJsonAdm(context);
                        break;
                    case "GuardarAsignacion":
                        GuardarAsignacion(context);
                        break;
                    case "CargarAreas":
                        CargarAreas(context);
                        break;
                    case "CargarEquipos":
                        CargarEquipos(context);
                        break;
                    case "ObtenerListadoTicketsManto":
                        ObtenerListadoTicketsManto(context);
                        break;
                    case "GuardarTicketManto":
                        GuardarTicketManto(context);
                        break;
                    case "UsuariosAdministradorManto":
                        UsuariosAdministradorManto(context);
                        break;
                    case "ImagenPathFin":
                        ImagenPathFin(context);
                        break;
                    case "CargarAdministradoresManto":
                        CargarAdministradoresManto(context);
                        break;
                    case "GuardarAsignacionManto":  
                        GuardarAsignacionManto(context);
                        break;
                    case "GuardarComentarioManto":
                        GuardarComentarioManto(context);
                        break;
                    case "ValidaUsuario":
                        ValidaUsuario(context);
                        break;
                    case "SubirArchivos":
                        SubirArchivos(context);
                        break;
                    case "SubirArchivosFinal":
                        SubirArchivosFinal(context);
                        break;
                }
            }
            catch (Exception ex)
            {
                context.Response.Write("{\"error\":\"" + ex.Message + "\"}");
            }


        }

        public void CargarServicios(HttpContext context)
        {
            var lista = new List<ItemCombo>();

            lista.Add(new ItemCombo { Id = "", Nombre = "Seleccionar opcion..." });

            using (SqlConnection conn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand("SELECT id, TipoServ FROM CatServicios WHERE estatus = 1", conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new ItemCombo
                        {
                            Id = reader["id"].ToString().Trim(),
                            Nombre = reader["TipoServ"].ToString().Trim()
                        });
                    }
                }
            }

            var json = new JavaScriptSerializer().Serialize(lista);
            context.Response.Write(json);
        }

        private void CargarCategorias(HttpContext context)
        {
            string id = context.Request["id"];

            var lista = new List<ItemCombo>();
            lista.Add(new ItemCombo { Id = "", Nombre = "Seleccionar opcion..." });

            using (SqlConnection conn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand("SELECT id, TipoCate FROM CatCategorias WHERE estatus = 1 AND idServ = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new ItemCombo
                        {
                            Id = reader["id"].ToString().Trim(),
                            Nombre = reader["TipoCate"].ToString().Trim()
                        });
                    }
                }
            }

            var json = new JavaScriptSerializer().Serialize(lista);
            context.Response.Write(json);
        }

        public class ItemCombo
        {
            public string Id { get; set; }
            public string Nombre { get; set; }
        }

        private void ObtenerListadoTickets(HttpContext context)
        {
            string id = context.Request["id"];
            int page = Convert.ToInt32(context.Request["page"]);
            int pageSize = Convert.ToInt32(context.Request["pageSize"]);
            string filtro = context.Request["filtro"];
            int tipo = Convert.ToInt32(context.Request["tipo"]);

            var lista = new List<object>();
            int total = 0;

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                using (SqlCommand cmd = new SqlCommand("spTicketsConsulta", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@fol", Convert.ToInt32(id));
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

            var resultado = new
            {
                Total = total,
                Data = lista
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(resultado));
        }

        public void GuardarTicket(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            try
            {
                string sereID = context.Request["sereID"];
                string perID = context.Request["perID"];
                string serInc = context.Request["serInc"];
                string catS = context.Request["catS"];
                string catC = context.Request["catC"];

                int fol = 0;
                string levanto = "";

                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    cn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(ser_ID), 0) AS Ultimo FROM Servicio", cn))
                    {
                        fol = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                        /*using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                reader.Read();
                                fol = Convert.ToInt32(reader["Ultimo"]) + 1;
                            }
                        }*/
                    }

                    using (SqlCommand cmd = new SqlCommand(@"INSERT INTO Servicio (ser_ID, sere_ID, per_ID_Levanto, ser_Incidente, ser_FechaIngreso, ser_FechaUltimoE, ser_DeptoQueAtiende) " +
                        "VALUES(@fol, @sereID, @perID, @serInc, getdate(), getdate(), 1)", cn))
                    {
                        cmd.Parameters.AddWithValue("@fol", fol);
                        cmd.Parameters.AddWithValue("@sereID", sereID);
                        cmd.Parameters.AddWithValue("@perID", perID);
                        cmd.Parameters.AddWithValue("@serInc", serInc);
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(@"INSERT INTO ServTipoCat (ser_ID, idServ, idCate) VALUES(@fol, @catS, @catC)", cn))
                    {
                        cmd.Parameters.AddWithValue("@fol", fol);
                        cmd.Parameters.AddWithValue("@catS", catS);
                        cmd.Parameters.AddWithValue("@catC", catC);
                        cmd.ExecuteNonQuery();
                    }

                    //string query = "INSERT INTO Servicio (ser_ID, sere_ID, per_ID_Levanto, ser_Incidente, ser_FechaIngreso, ser_FechaUltimoE, ser_DeptoQueAtiende) " +
                    //    "VALUES('" + fol.ToString() + "', '" + sereID + "', '" + perID + "', '" + serInc + "', getdate(), getdate(), 1)";

                    //SqlCommand cmnd;
                    //cmnd = cn.CreateCommand();
                    //cmnd.CommandText = query;
                    //cmnd.ExecuteNonQuery();
                    //cmnd.Dispose();

                    //query = "INSERT INTO ServTipoCat (ser_ID, idServ, idCate) " +
                    //    "VALUES('" + fol.ToString() + "', '" + catS + "', '" + catC + "')";
                    //cmnd = cn.CreateCommand();
                    //cmnd.CommandText = query;
                    //cmnd.ExecuteNonQuery();
                    //cmnd.Dispose();
                }

                levanto = UsuariosLevanto(perID);
                EnviarCorreo(fol.ToString(), levanto, serInc, perID);

                var resultado = new { success = true, folio = fol };
                JavaScriptSerializer js = new JavaScriptSerializer();
                context.Response.Write(js.Serialize(resultado));
            }
            catch (Exception ex) 
            {
                var error = new { success = false, message = ex.Message };

                JavaScriptSerializer js = new JavaScriptSerializer();
                context.Response.Write(js.Serialize(error));
            }
        }

        private string UsuariosLevanto(string id)
        {
            string per_copia = "";

            SqlConnection conn = new SqlConnection(cadena);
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

        private void EnviarCorreo(string folio, string reporto, string problema, string perID)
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

        private string BodyCorreo(string folio, string reporto, string problema)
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
                                                    //"<a href = 'htp://192.168.123.4:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                    "<a href = 'http://189.206.160.206:82/Tickets/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder local" +
                                                    "</a> &nbsp;" +
                                                    //"<a href = 'ttp://189.206.160.206:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                    "<a href = 'http://189.206.160.206:82/Tickets/PaginaLogin.html'" +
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

        private string UsuariosCopiaCorreo(string id)
        {
            string per_copia = "";

            SqlConnection conn = new SqlConnection(cadena);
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

        public void ListadoTicketsSelectJson(HttpContext context)
        {
            string id = context.Request["folio"];
            DataTable dataTable = new DataTable();
            dataTable = ListadoTicketsSelect(id);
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

            var resultado = new
            {
                Data = lista
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(resultado));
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

        private DataTable ListadoTicketsSelect(string id)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("descripcion", typeof(string));
            dt.Columns.Add("asignado", typeof(string));
            dt.Columns.Add("fechaticket", typeof(string));
            dt.Columns.Add("fechaestimada", typeof(string));
            dt.Columns.Add("fechafin", typeof(string));
            dt.Columns.Add("duracion", typeof(string));

            SqlConnection conn = new SqlConnection(cadena);
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT REPLACE(RTRIM(ser_Incidente), CHAR(13) + CHAR(10), ' ') AS Descripcion, RTRIM(ser_Nombre_Atiende) AS Atiende, FORMAT(ser_FechaIngreso, 'dd/MM/yyyy HH:mm') AS Fecha, " +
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

        public void ImagenPath(HttpContext context)
        {
            string folio = context.Request["folio"];
            string carpeta = HttpContext.Current.Server.MapPath("~/FotosMantoTickets/");
            //string carpeta = "ttp://189.206.160.206:81/Tickets2/FotosMantoTickets/";
            string rutajpg = Path.Combine(carpeta, folio + ".jpg");
            string rutapng = Path.Combine(carpeta, folio + ".png");
            string rutajpeg = Path.Combine(carpeta, folio + ".jpeg");
            string rutaRelativa = "";
            if (File.Exists(rutajpg))
            {
                rutaRelativa = "FotosMantoTickets/" + folio + ".jpg";
                //rutaRelativa = "htp://189.206.160.206:81/Tickets2/FotosMantoTickets/" + folio + ".jpg";
            }
            else if (File.Exists(rutapng))
            {
                rutaRelativa = "FotosMantoTickets/" + folio + ".png";
                //rutaRelativa = "ttp://189.206.160.206:81/Tickets2/FotosMantoTickets/" + folio + ".png";
            }
            else if (File.Exists(rutajpeg))
            {
                rutaRelativa = "FotosMantoTickets/" + folio + ".jpeg";
                //rutaRelativa = "ttp://189.206.160.206:81/Tickets2/FotosMantoTickets/" + folio + ".jpeg";
            }
            else
            {
                rutaRelativa = "no_imagen";
            }

            var resultado = new { Data = rutaRelativa };

            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(resultado));
        }

        public static bool ExisteArchivoAsync(string url)
        {
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "HEAD";
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    return response.StatusCode == HttpStatusCode.OK;
                }
            }
            catch (WebException ex)
            {
                if(ex.Response is HttpWebResponse resp && resp.StatusCode == HttpStatusCode.NotFound)
                    return false;
                return false;
            }
            
        }

        public void GuardarComentario(HttpContext context)
        {
            string folio = context.Request["folio"];
            string comentario = context.Request["comentario"];
            string registro = context.Request["registro"];
            string tipo = context.Request["tipo"];

            string reg = "";
            string levanto = "";
            string incidente = "";
            string atiende = "";
            using (SqlConnection cn = new SqlConnection(cadena))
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
            //return reg;
            var resultado = new
            {
                Data = reg
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(resultado));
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
                                                    //"<a href = 'htp://192.168.123.4:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                    "<a href = 'http://189.206.160.206:82/Tickets/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder local" +
                                                    "</a> &nbsp;" +
                                                    //"<a href = 'ttp://189.206.160.206:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                    "<a href = 'http://189.206.160.206:82/Tickets/PaginaLogin.html'" +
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

        public string UsuariosCorreoLevanto(string id)
        {
            string per_copia = "";

            SqlConnection conn = new SqlConnection(cadena);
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

        public class ListaTicketComentario
        {
            public string Fecha { get; set; }
            public string Comentario { get; set; }
            public string Nombre { get; set; }
            public string Tipo { get; set; }
        }

        public void CargarComentarios(HttpContext context)
        {
            string id = context.Request["folio"];
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Fecha", typeof(string));
            dataTable.Columns.Add("Comentario", typeof(string));
            dataTable.Columns.Add("Nombre", typeof(string));
            dataTable.Columns.Add("Tipo", typeof(string));
            SqlConnection conn = new SqlConnection(cadena);
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT FORMAT(A.Fecha, 'dd-MM-yyyy HH:mm') AS Fecha, A.Comentario, CONCAT(RTRIM(B.per_Nombre), ' ', RTRIM(B.per_ApePat)) AS Nombre, A.Tipo " +
                "FROM Comentarios A " +
                "INNER JOIN Persona B ON A.per_ID = B.per_ID " +
                "WHERE A.ser_ID = '" + id + "' AND A.Estado = 1";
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

            var resultado = new
            {
                Data = lista
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(resultado));
        }

        public void ConteoAsignadosSolicitados(HttpContext context)
        {
            int conteo = 0;
            int tipo = Convert.ToInt32(context.Request["tipo"]);
            int per = Convert.ToInt32(context.Request["per"]);
            string adm = context.Request["adm"];
            int depto = Convert.ToInt32(context.Request["depto"]);
            SqlConnection conn = new SqlConnection(cadena);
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
            //return conteo;

            var resultado = new
            {
                Data = conteo
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(resultado));
        }

        public void UsuariosAdministrador(HttpContext context)
        {
            string id = context.Request["id"];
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

            var resultado = new
            {
                Data = lista
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(resultado));
        }

        public class UsuarioAdmin
        {
            public string Admin { get; set; }

        }

        public class ItemComboAdministradorManto
        {
            public string IdAdm { get; set; }
            public string NombreAdm { get; set; }
        }

        public void CargarAdministradores(HttpContext context)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("IdAdm", typeof(string));
            dataTable.Columns.Add("NombreAdm", typeof(string));
            SqlConnection conn = new SqlConnection(cadena);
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

            var resultado = new
            {
                Data = lista
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(resultado));


        }

        public void ListadoTicketsSelectJsonAdm(HttpContext context)
        {
            string folio = context.Request["folio"];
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

            var resultado = new
            {
                Data = lista
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(resultado));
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

            SqlConnection conn = new SqlConnection(cadena);
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT REPLACE(RTRIM(ser_Incidente), CHAR(13) + CHAR(10), ' ') AS Descripcion, RTRIM(ser_Nombre_Atiende) AS Atiende, FORMAT(ser_FechaIngreso, 'dd/MM/yyyy HH:mm') AS Fecha, " +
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

        public void GuardarAsignacion(HttpContext context)
        {
            //string serID, string asignado, string fecha, string estado
            int fol = 0;
            string query = "";
            string levanto = "";
            string incidente = "";
            string perIDLev = "";


            string serID = context.Request["serID"];
            string estado = context.Request["estado"];
            string asignado = context.Request["asignado"];
            string fecha = context.Request["fecha"];
            using (SqlConnection cn = new SqlConnection(cadena))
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

            var resultado = new
            {
                Data = fol
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(resultado));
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
                                                    //"<a href = 'htp://192.168.123.4:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                    "<a href = 'http://189.206.160.206:82/Tickets/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder local" +
                                                    "</a> &nbsp;" +
                                                    //"<a href = 'ttp://189.206.160.206:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                    "<a href = 'http://189.206.160.206:82/Tickets/PaginaLogin.html'" +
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
                                                    //"<a href = 'ttp://192.168.123.4:81/encuesta/encuesta.htm?folio=14035'" +
                                                    "<a href = 'http://189.206.160.206:81/encuesta/encuesta.htm?folio=" + folio + "'" +
                                                        "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder local" +
                                                    "</a> &nbsp;" +
                                                    //"<a href = 'htp://189.206.160.206:81/encuesta/encuesta.htm?folio=14035'" +
                                                    "<a href = 'http://189.206.160.206:81/encuesta/encuesta.htm?folio=" + folio + "'" +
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

        //-- Mantenimiento -- //
        public void CargarAreas(HttpContext context)
        {
            var lista = new List<ItemCombo>();

            lista.Add(new ItemCombo { Id = "", Nombre = "Seleccionar opcion..." });

            using (SqlConnection conn = new SqlConnection(cadenaGab))
            using (SqlCommand cmd = new SqlCommand("select distinct area_equipo from tb_man_cat_equipos where area_equipo != '                    '", conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new ItemCombo
                        {
                            Id = reader["area_equipo"].ToString().Trim(),
                            Nombre = reader["area_equipo"].ToString().Trim()
                        });
                    }
                }
            }

            var json = new JavaScriptSerializer().Serialize(lista);
            context.Response.Write(json);
        }

        public class ItemComboEquipos
        {
            public string Id { get; set; }
            public string Nombre { get; set; }
        }
        public void CargarEquipos(HttpContext context)
        {
            string area = context.Request["area"];
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Id", typeof(string));
            dataTable.Columns.Add("Nombre", typeof(string));
            SqlConnection conn = new SqlConnection(cadenaGab);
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

            var json = new JavaScriptSerializer().Serialize(lista);
            context.Response.Write(json);
        }

        public void ObtenerListadoTicketsManto(HttpContext context)
        {
            string id = context.Request["id"];
            int page = Convert.ToInt32(context.Request["page"]);
            int pageSize = Convert.ToInt32(context.Request["pageSize"]);
            string filtro = context.Request["filtro"];
            int tipo = Convert.ToInt32(context.Request["tipo"]);

            var lista = new List<object>();
            int total = 0;

            using (SqlConnection cn = new SqlConnection(cadena))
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
            //return new { Total = total, Data = lista };
            var resultado = new
            {
                Total = total,
                Data = lista
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(resultado));
        }

        public void GuardarTicketManto(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            try
            {
                string sereID = context.Request["sereID"];
                string perID = context.Request["perID"];
                string serInc = context.Request["serInc"];
                string catS = context.Request["catS"];
                string catC = context.Request["catC"];

                int fol = 0;
                string levanto = "";

                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    cn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(ser_ID), 0) AS Ultimo FROM Servicio", cn))
                    {
                        fol = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                        /*using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                reader.Read();
                                fol = Convert.ToInt32(reader["Ultimo"]) + 1;
                            }
                        }*/
                    }

                    using (SqlCommand cmd = new SqlCommand(@"INSERT INTO Servicio (ser_ID, sere_ID, per_ID_Levanto, ser_Incidente, ser_FechaIngreso, ser_FechaUltimoE, ser_DeptoQueAtiende, ser_Area, ser_Equipo) " +
                        "VALUES(@fol, @sereID, @perID, @serInc, getdate(), getdate(), 5, @catS, @catC)", cn))
                    {
                        cmd.Parameters.AddWithValue("@fol", fol);
                        cmd.Parameters.AddWithValue("@sereID", sereID);
                        cmd.Parameters.AddWithValue("@perID", perID);
                        cmd.Parameters.AddWithValue("@serInc", serInc);
                        cmd.Parameters.AddWithValue("@catS", catS);
                        cmd.Parameters.AddWithValue("@catC", catC);
                        cmd.ExecuteNonQuery();
                    }

                    //string query = "INSERT INTO Servicio (ser_ID, sere_ID, per_ID_Levanto, ser_Incidente, ser_FechaIngreso, ser_FechaUltimoE, ser_DeptoQueAtiende) " +
                    //    "VALUES('" + fol.ToString() + "', '" + sereID + "', '" + perID + "', '" + serInc + "', getdate(), getdate(), 1)";

                    //SqlCommand cmnd;
                    //cmnd = cn.CreateCommand();
                    //cmnd.CommandText = query;
                    //cmnd.ExecuteNonQuery();
                    //cmnd.Dispose();

                    //query = "INSERT INTO ServTipoCat (ser_ID, idServ, idCate) " +
                    //    "VALUES('" + fol.ToString() + "', '" + catS + "', '" + catC + "')";
                    //cmnd = cn.CreateCommand();
                    //cmnd.CommandText = query;
                    //cmnd.ExecuteNonQuery();
                    //cmnd.Dispose();
                }

                levanto = UsuariosLevanto(perID);
                EnviarCorreoManto(fol.ToString(), levanto, serInc, perID);

                var resultado = new { success = true, folio = fol };
                JavaScriptSerializer js = new JavaScriptSerializer();
                context.Response.Write(js.Serialize(resultado));
            }
            catch (Exception ex)
            {
                var error = new { success = false, message = ex.Message };

                JavaScriptSerializer js = new JavaScriptSerializer();
                context.Response.Write(js.Serialize(error));
            }
        }

        public void EnviarCorreoManto(string folio, string reporto, string problema, string perID)
        {
            //string correos = "aldosoto@mrlucky.com.mx, mantenimiento@mrlucky.com.mx";
            string correos = "aescamilla@mrlucky.com.mx";
            string usuarios_copia = ""; //UsuariosCopiaCorreoManto(perID);

            MailMessage message = new MailMessage();
            message.Subject = "Sistema de Tickets";
            message.SubjectEncoding = Encoding.UTF8;
            message.To.Add(correos);
            if (usuarios_copia != "")
            {
                if(usuarios_copia.Contains(","))
                    message.CC.Add(usuarios_copia.Replace(",", ";"));
                else
                    message.CC.Add(usuarios_copia);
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

            SqlConnection conn = new SqlConnection(cadena);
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
                                                    //"<a href = 'ttp://192.168.123.4:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                    "<a href = 'http://189.206.160.206:82/Tickets/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder local" +
                                                    "</a> &nbsp;" +
                                                    //"<a href = 'ttp://189.206.160.206:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                    "<a href = 'http://189.206.160.206:82/Tickets/PaginaLogin.html'" +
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

        public void UsuariosAdministradorManto(HttpContext context)
        {
            string id = context.Request["id"];
            string per_copia = "Administrador";
            SqlConnection conn = new SqlConnection(cadena);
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

            var resultado = new
            {
                Data = lista
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(resultado));
        }

        public void ImagenPathFin(HttpContext context)
        {
            string folio = context.Request["folio"];
            string carpeta = HttpContext.Current.Server.MapPath("~/FotosMantoTickets/Finalizado/");
            //string carpeta = "189.206.160.206:81/Tickets2/FotosMantoTickets/Finalizado/";
            string rutajpg = Path.Combine(carpeta, folio + ".jpg");
            string rutapng = Path.Combine(carpeta, folio + ".png");
            string rutajpeg = Path.Combine(carpeta, folio + ".jpeg");
            string rutaRelativa = "";
            if (File.Exists(rutajpg))
            {
                rutaRelativa = "FotosMantoTickets/Finalizado/" + folio + ".jpg";
                //rutaRelativa = "ttp://189.206.160.206:81/Tickets2/FotosMantoTickets/Finalizado/" + folio + ".jpg";
            }
            else if (File.Exists(rutapng))
            {
                rutaRelativa = "FotosMantoTickets/Finalizado/" + folio + ".png";
                //rutaRelativa = "ttp://189.206.160.206:81/Tickets2/FotosMantoTickets/Finalizado/" + folio + ".png";
            }
            else if (File.Exists(rutajpeg))
            {
                rutaRelativa = "FotosMantoTickets/Finalizado/" + folio + ".jpeg";
                //rutaRelativa = "ttp://189.206.160.206:81/Tickets2/FotosMantoTickets/Finalizado/" + folio + ".jpeg";
            }
            else
            {
                rutaRelativa = "no_imagen";
            }

            var resultado = new { Data = rutaRelativa };

            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(resultado));
        }

        public class ItemComboAdministrador
        {
            public string IdAdm { get; set; }
            public string NombreAdm { get; set; }
        }
        public void CargarAdministradoresManto(HttpContext context)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("IdAdm", typeof(string));
            dataTable.Columns.Add("NombreAdm", typeof(string));
            SqlConnection conn = new SqlConnection(cadenaGab);
            conn.Open();
            SqlCommand cmd;
            SqlDataReader reader;
            cmd = conn.CreateCommand();
            cmd.CommandText = "select RTRIM(nom_empleado) as NombreAdm from tb_man_cat_empleado where estatus_empleado = 'A' ORDER BY nom_empleado";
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

            var resultado = new
            {
                Data = lista
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(resultado));


        }

        public void GuardarAsignacionManto(HttpContext context)
        {
            //string serID, string asignado, string fecha, string estado
            int fol = 0;
            string query = "";
            string levanto = "";
            string incidente = "";
            string perIDLev = "";


            string serID = context.Request["serID"];
            string estado = context.Request["estado"];
            string asignado = context.Request["asignado"];
            string fecha = context.Request["fecha"];
            using (SqlConnection cn = new SqlConnection(cadena))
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

            var resultado = new
            {
                Data = fol
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(resultado));
        }

        public void EnviarCorreoAsignacionManto(string folio, string reporto, string incidente, string fecha, string atendio, string perIDLev)
        {
            string correosSistemas = "aescamilla@mrlucky.com.mx"; // "aldosoto@mrlucky.com.mx; mantenimiento@mrlucky.com.mx";
            string correos = "aescamilla@mrlucky.com.mx";//UsuariosCorreoLevanto(perIDLev);
            string usuarios_copia = ""; //UsuariosCopiaCorreo(perIDLev);

            MailMessage message = new MailMessage();
            message.Subject = "Sistema de Tickets - Asignacion";
            message.SubjectEncoding = Encoding.UTF8;
            message.To.Add(correos);
            if (usuarios_copia != "")
            {
                if(usuarios_copia.Contains(","))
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
                                                    //"<a href = 'htp://192.168.123.4:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                    "<a href = 'http://189.206.160.206:82/Tickets/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder local" +
                                                    "</a> &nbsp;" +
                                                    "<a href = 'http://189.206.160.206:82/Tickets/PaginaLogin.html'" +
                                                    //"<a href = 'ttp://189.206.160.206:81/Tickets2/Tickets2/PaginaLogin.html'" +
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
            string correosSistemas = "aescamilla@mrlucky.com.mx";  //"aldosoto@mrlucky.com.mx; mantenimiento@mrlucky.com.mx";
            string correos = "aescamilla@mrlucky.com.mx"; // UsuariosCorreoLevanto(perIDLev);
            string usuarios_copia = ""; // UsuariosCopiaCorreo(perIDLev);

            MailMessage message = new MailMessage();
            message.Subject = "Sistema de Tickets - Finalizacion";
            message.SubjectEncoding = Encoding.UTF8;
            message.To.Add(correos);
            if (usuarios_copia != "")
            {
                if(usuarios_copia.Contains(","))
                    message.CC.Add(usuarios_copia.Replace(",", ";"));
                else
                    message.CC.Add(usuarios_copia);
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
                                                    //"<a href = 'ttp://192.168.123.4:81/encuesta/encuesta.htm?folio=14035'" +
                                                    "<a href = 'http://189.206.160.206:81/encuesta/encuesta.htm?folio=" + folio + "'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder local" +
                                                    "</a> &nbsp;" +
                                                    //"<a href = 'ttp://189.206.160.206:81/encuesta/encuesta.htm?folio=14035'" +
                                                    "<a href = 'http://189.206.160.206:81/encuesta/encuesta.htm?folio=" + folio + "'" +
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

        public void EnviarCorreoComentarioManto(string folio, string reporto, string incidente, string atendio, string perIDLev, string comentario)
        {
            string correosSistemas = "aescamilla@mrlucky.com.mx"; // "aldosoto@mrlucky.com.mx; mantenimiento@mrlucky.com.mx";
            string correos = "aescamilla@mrlucky.com.mx"; // UsuariosCorreoLevanto(perIDLev); //"";
            string usuarios_copia = ""; //UsuariosCopiaCorreo(perIDLev);

            MailMessage message = new MailMessage();
            message.Subject = "Sistema de Tickets - Comentario";
            message.SubjectEncoding = Encoding.UTF8;
            message.To.Add(correos);
            message.CC.Add(correosSistemas);
            if (usuarios_copia != "")
            {
                if (usuarios_copia.Contains(","))
                    message.CC.Add(usuarios_copia.Replace(",", ";"));
                else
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
                                                    //"<a href = 'htp://192.168.123.4:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                    "<a href = 'http://189.206.160.206:82/Tickets/PaginaLogin.html'" +
                                                       "style = 'background-color:#3f51b5; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:4px; font-weight:bold;'>" +
                                                      "Acceder local" +
                                                    "</a> &nbsp;" +
                                                    //"<a href = 'htp://189.206.160.206:81/Tickets2/Tickets2/PaginaLogin.html'" +
                                                    "<a href = 'http://189.206.160.206:82/Tickets/PaginaLogin.html'" +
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

        public void GuardarComentarioManto(HttpContext context)
        {
            string folio = context.Request["folio"];
            string comentario = context.Request["comentario"];
            string registro = context.Request["registro"];
            string tipo = context.Request["tipo"];

            string reg = "";
            string levanto = "";
            string incidente = "";
            string atiende = "";
            using (SqlConnection cn = new SqlConnection(cadena))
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
            //return reg;
            var resultado = new
            {
                Data = reg
            };

            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(resultado));
        }

        public void ValidaUsuario(HttpContext context)
        {
            string usu = context.Request["usu"]; 
            string pass = context.Request["pass"]; 
            string depto = context.Request["depto"];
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


            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(val));

        }

        public void SubirArchivos(HttpContext context)
        {
            context.Response.ContentType = "application/json";

            try
            {
                if (context.Request.Files.Count > 0)
                {
                    var archivo = context.Request.Files["archivo1"];
                    if (archivo != null && archivo.ContentLength > 0)
                    {
                        string ruta = context.Server.MapPath("~/FotosMantoTickets/");
                        //string ruta = context.Server.MapPath("ttp://189.206.160.206:81/Tickets2/FotosManto/");
                        //string ruta = @"\\192.168.123.4\Tickets2\FotosMantoTickets\";
                        //string extension = Path.GetExtension(archivo.FileName);
                        string nombreFinal = Path.GetFileName(archivo.FileName);

                        string destino = Path.Combine(ruta, nombreFinal);


                        /*var credenciales = new NetworkCredential(@"192.168.123.4\sistemas-2", "gusis002$");

                        using (new NetworkConnection(@"\\192.168.123.4\Tickets2\", credenciales))
                        {
                            
                        }*/

                        archivo.SaveAs(destino);


                    }
                }
                context.Response.Write("{\"status\":\"ok\"}");
            }
            catch (Exception ex)
            {
                context.Response.Write("{\"status\":\"error\",\"mensaje\":\"" + ex.Message + "\"}");
            }
        }

        public void SubirArchivosFinal(HttpContext context)
        {
            context.Response.ContentType = "application/json";

            try
            {
                if (context.Request.Files.Count > 0)
                {
                    var archivo = context.Request.Files["archivo1"];
                    if (archivo != null && archivo.ContentLength > 0)
                    {
                        string ruta = context.Server.MapPath("~/FotosMantoTickets/Finalizado/");
                        //string ruta = context.Server.MapPath("ttp://189.206.160.206:81/Tickets2/FotosManto/Finalizado/");
                        //string ruta = @"\\189.206.160.206:81\Tickets2\FotosMantoTickets\";
                        //string ruta = @"\\192.168.123.4\Tickets2\FotosMantoTickets\Finalizado\";

                        //string extension = Path.GetExtension(archivo.FileName);
                        //string nombreFinal = archivo.FileName;
                        string nombreFinal = Path.GetFileName(archivo.FileName);

                        string destino = Path.Combine(ruta, nombreFinal);

                        /*var credenciales = new NetworkCredential(@"192.168.123.4\sistemas-2", "gusis002$");

                        using (new NetworkConnection(@"\\192.168.123.4\Tickets2\", credenciales))
                        {
                            
                        }*/
                        archivo.SaveAs(destino);

                    }
                }
                context.Response.Write("{\"status\":\"ok\"}");
            }
            catch (Exception ex)
            {
                context.Response.Write("{\"status\":\"error\",\"mensaje\":\"" + ex.Message + "\"}");
            }
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }


    }
}