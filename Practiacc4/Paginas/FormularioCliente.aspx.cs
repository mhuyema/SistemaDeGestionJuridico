//using SistemaDeGestionJuridico.Datos;
//using SistemaDeGestionJuridico.Entidades;
//using SistemaDeGestionJuridico.Negocio;
//using System;
//using System.Collections.Generic;

//namespace Web

//{
//    public partial class FormularioCliente : System.Web.UI.Page
//    {
//        protected void Page_Load(object sender, EventArgs e)
//        {

//        }

//        protected void Button1_Click(object sender, EventArgs e)
//        {

//            Persona persona = new Persona();
//            persona.Nombre = nombreCliente.Text;
//            persona.Apellido = ApellidoCliente.Text;
//            persona.Telefono = int.Parse(TelefonoCliente.Text);
//            persona.Email = emailAdress.Text;
//            persona.Direccion = DireccionCliente.Text;
//            persona.FechaAlta = DateTime.UtcNow;
//            persona.ClienteActivo = true;
//            persona.ReferenciaDeAcercamiento = DescripcionDeComoNosConocio.Text;


//            PersonaService personas = new PersonaService();
//            personas.agregarPersona(persona);
//            List<Persona> personasEnBase = personas.listarClientes();
//            Session["Clientes"] = personas.listarClientes();        
//            Response.Redirect("VistaDeData", false);


//        }
//    }
//}
