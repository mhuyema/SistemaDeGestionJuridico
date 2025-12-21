using SistemaDeGestionJuridico.Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SistemaDeGestionJuridico.Entidades;

namespace SistemaDeGestionJuridico
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (SeguridadService.SesionActiva(Session["usuario"]))
            {
                User usuarioActivo = (User)Session["usuario"];
                Perfil.Visible = true;
                Login.Visible = false;
                CerrarSesion.Visible = true;
                MiEstudio.Visible = true;
                ImagenPerfil.ImageUrl = usuarioActivo.RutaImagenperfil;

            }

        }

        protected void CerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Remove("usuario");
            Login.Visible = true;
            CerrarSesion.Visible = false;
            Response.Redirect("Home.aspx", false);
        }
    }
}