using SistemaDeGestionJuridico.Datos;
using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaDeGestionJuridico.Paginas
{
    public partial class IngresoDeCasos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["user"] != null)

            {
                User usuario = (User)Session["user"];
                AutoRepository service = new AutoRepository();
                DVGcLIENTES.DataSource = service.ObtenerTodosPorIDUSER(usuario.Id);
                DVGcLIENTES.DataBind();

            }

        }




        protected void sumarCliente_Click(object sender, EventArgs e)
        {
            Response.Redirect("AltaCliente.aspx", false);
        }

        protected void SeleccionarCliente_Click(object sender, EventArgs e)
        {
            DVGcLIENTES.Visible = true;

        }

        protected void SeleccionarEmpleadoResponsable_Click(object sender, EventArgs e)
        {

        }

        protected void DVGcLIENTES_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}