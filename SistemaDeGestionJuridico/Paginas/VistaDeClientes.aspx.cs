using SistemaDeGestionJuridico.Datos;
using SistemaDeGestionJuridico.Entidades;
using SistemaDeGestionJuridico.Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaDeGestionJuridico.Paginas
{
    public partial class VistaDeClientes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!SeguridadService.SesionActiva(Session["usuario"]))
            {
                Response.Redirect("Login.aspx", false);
            }
            else if (Session["SesionDeEstudio"] != null)
            {
                if (!IsPostBack)
                {
                    CargarClientes();
                }
            }
            else
            {
                Response.Redirect("Home.aspx", false);
            }


        }

        protected void dvgClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            var seleccion = dvgClientes.SelectedRow.Cells[0].Text;
            Session.Add("idSeleccionado", seleccion);
            Response.Redirect("PerfilCliente.aspx",false);

        }


        protected void AgregarCliente_Click1(object sender, EventArgs e)
        {
            Response.Redirect("AltaCliente.aspx", false);

        }

        private void CargarClientes()
        {
            try
            {
                Estudio est = (Estudio)Session["SesionDeEstudio"];
                PersonaRepository personaRepository = new PersonaRepository();

                List<Persona> clientes = personaRepository.ObtenerTodosPorEstudio(est.IdEstudio);

                dvgClientes.DataSource = clientes;
                dvgClientes.DataBind();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}