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
    public partial class AltaCliente : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void DarDeAlta_Click(object sender, EventArgs e)
        {
            if (Session["SesionDeEstudio"] != null) 
            {
                Estudio sesionEst = (Estudio)Session["SesionDeEstudio"];
                Persona person = new Persona();
                person.Nombre = NombreCliente.Text;
                person.Apellido = ApellidoCliente.Text;
                person.Direccion = DireccionCliente.Text;
                person.Email = EmailCliente.Text;
                person.Telefono = Telefono.Text;
                person.Dni = DNI.Text;
                person.FechaAlta = DateTime.Now;
                person.IdEstudio = sesionEst.IdEstudio;
                PersonaService personaService = new PersonaService();
                personaService.GuardarCliente(person);

                Response.Redirect("VistaDeClientes", false);
            }

        }
    }
}