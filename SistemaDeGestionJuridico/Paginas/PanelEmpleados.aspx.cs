using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaDeGestionJuridico.Paginas
{
    public partial class PanelEmpleados : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void DarDeAltaEmpleado_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("AltaEmpleado.aspx", false);
        }

        protected void listarEmpleado_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("VistaDeEmpleados.aspx", false);
        }
    }
}