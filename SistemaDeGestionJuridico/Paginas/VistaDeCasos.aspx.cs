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
    public partial class VistaDeCasos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (Session["idObtenido"] != null)
                {
                    EmpleadoRepository empleadoRepository = new EmpleadoRepository();
                    int id = (int)Session["idObtenido"];
                    empleadoRepository.Get(id);
                    AutoRepository service = new AutoRepository();
                    List<Auto> list = service.ObtenerTodosPorIDUSER(id);
                    dvgAutos.DataSource = list;
                    dvgAutos.DataBind();
                }
                else
                {
                    Response.Redirect("Login.aspx", false);
                }
            }
            catch (Exception ex)
            {
                Session.Add("Error", ex);
            }
        }

        protected void AgregarAuto_Click(object sender, EventArgs e)
        {
            Response.Redirect("AltaCasos.aspx", false);
        }

        protected void dvgAutos_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Redirect("PerfilAuto.aspx", false);
        }
    }
}