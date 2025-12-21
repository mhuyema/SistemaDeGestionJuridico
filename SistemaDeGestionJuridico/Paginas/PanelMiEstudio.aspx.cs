using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaDeGestionJuridico
{
    public partial class MiEstudio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["SesionDeEstudio"] != null)
            {
                Estudio est = (Estudio)Session["SesionDeEstudio"];
                string nombreEstudio = est.Nombre;
                EstudioBienvenida.Text = "Estudio juridico: " + nombreEstudio;
            }
            else 
            {
                Response.Redirect("Login.aspx", false);
            }
            
        }
    }
}