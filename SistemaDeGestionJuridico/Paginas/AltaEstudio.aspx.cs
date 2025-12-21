using SistemaDeGestionJuridico.Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SistemaDeGestionJuridico.Entidades;

namespace SistemaDeGestionJuridico.Paginas
{
    public partial class AltaEstudio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void CrearEstudio_Click(object sender, EventArgs e)
        {
            if (Session["usuario"] != null)
            {
                EstudioRepository service = new EstudioRepository();
                User usuarioActivo = (User)Session["usuario"];
                string nombreEstudio = NombreEstudio.Text;
                Estudio est = new Estudio();
                est.Nombre= nombreEstudio;
                est.userManager = usuarioActivo.Id;
                est.IdEstudio= service.GuardarYRetornarID(est);
                Session.Add("SesionDeEstudio", est);
                Response.Redirect("MiEstudio.aspx", false);
            }
            else 
            {
                Response.Redirect("Login.aspx", false);
            }

        }
    }
}