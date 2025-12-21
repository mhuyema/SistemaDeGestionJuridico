using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SistemaDeGestionJuridico.Datos;
using SistemaDeGestionJuridico.Entidades;
using SistemaDeGestionJuridico.Negocio;

namespace SistemaDeGestionJuridico
{
    public partial class Registrate : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void EnviarRegistro_Click(object sender, EventArgs e)
        {
            string email = emailIngresado.Text;
            string pass = passIngresada.Text;
            bool esAdmin = EsAdmin.Checked;
            User usuario = new User(email, pass,esAdmin);
            UserRepository usuarioRepository = new UserRepository();
            if (!usuarioRepository.ExisteEmail(usuario.Usuario))
            {
                var Idusuario = usuarioRepository.Registrarusuario(usuario);
                usuario.Id = Idusuario;
                Session.Add("usuario", usuario);
                Response.Redirect("Bienvenida.aspx", false);
            }
            else
            {
                LabelError.Text = "Este usuario ya esta registrado, por favor inicie sesion";
                AlertError.Visible = true;
                LabelError.Visible = true;


            }
        }
    }
}