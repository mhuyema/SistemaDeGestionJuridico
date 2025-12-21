using SistemaDeGestionJuridico.Datos;
using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaDeGestionJuridico
{
    public partial class PerfilCliente : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["idSeleccionado"]!= null) 
            {
                PersonaRepository personaRepository = new PersonaRepository();
                Persona person = personaRepository.Get(Convert.ToInt32(Session["idSeleccionado"]));
                Nombre.Text = person.Nombre;
                Apellido.Text = person.Apellido;
                Dni.Text = person.Dni;
                Telefono.Text = person.Telefono;
                email.Text = person.Email;
                Direccion.Text = person.Direccion;
            }
            else 
            {
                Response.Redirect("VistaDeCliente.aspx", false);
            }
        }
    }
}