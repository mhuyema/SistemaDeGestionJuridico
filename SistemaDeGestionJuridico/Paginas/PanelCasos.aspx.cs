using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaDeGestionJuridico.Paginas
{
    public partial class PanelCasos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void listarCasos_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("VistaDeCasos.aspx", false);
        }

        protected void DarDeAltaCaso_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("AltaCasos.aspx", false);
        }
    }
}