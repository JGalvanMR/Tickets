using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace Tickets2
{
    /// <summary>
    /// Descripción breve de SubirArchivos
    /// </summary>
    public class SubirArchivos : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {
            //context.Response.ContentType = "text/plain";
            //context.Response.Write("Hola a todos");
            context.Response.ContentType = "application/json";

            try
            {
                if (context.Request.Files.Count > 0)
                {
                    var archivo = context.Request.Files["archivo1"];
                    if (archivo != null && archivo.ContentLength > 0)
                    {
                        string ruta = context.Server.MapPath("~/FotosManto/");

                        //string extension = Path.GetExtension(archivo.FileName);
                        string nombreFinal = archivo.FileName;

                        archivo.SaveAs(Path.Combine(ruta, nombreFinal));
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