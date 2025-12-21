using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SistemaDeGestionJuridico.Entidades;
using SistemaDeGestionJuridico.Negocio;

namespace SistemaDeGestionJuridico.Paginas
{
    public partial class VistaDeEmpleados : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["SesionDeEstudio"] != null)
            {
                Estudio est = (Estudio)Session["SesionDeEstudio"];
                FabricaEmpleadosService service = new FabricaEmpleadosService();
                List <Empleado> emp = service.RecuperarTodosPorIdEstudio(est.IdEstudio);
                dvgEmpleados.DataSource = emp;
                dvgEmpleados.DataBind();

            }
        }

        protected void dvgEmpleados_SelectedIndexChanged(object sender, EventArgs e)
        {
            string seleccion = (dvgEmpleados.SelectedRow.Cells[0].Text);

            Session.Add("IdObtenido", seleccion);
            Response.Redirect("PerfilEmpleado.aspx", false);

        }

        protected void AgregarEmpleado_Click(object sender, EventArgs e)
        {
            Response.Redirect("AltaEmpleado.aspx", false);
        }
    }
}