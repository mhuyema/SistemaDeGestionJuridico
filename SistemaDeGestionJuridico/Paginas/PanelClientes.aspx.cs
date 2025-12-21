using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaDeGestionJuridico.Paginas
{
    public partial class PanelClientes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void listarCliente_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("VistaDeClientes.aspx", false);

        }

        protected void DarDeAltaCliente_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("AltaCliente.aspx");
        }
    }
}