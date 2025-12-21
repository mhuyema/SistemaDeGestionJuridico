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
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void EnviarLogin_Click(object sender, EventArgs e)
        {
            string user = emailText.Text;
            string pass = contraseña.Text;
            if (!string.IsNullOrEmpty(user) && !string.IsNullOrEmpty(pass))
            {
                User usuario = new User(user, pass);
                UserRepository usuarioRepository = new UserRepository();
                if (usuarioRepository.IniciarSesion(usuario))
                {
                    Session.Add("usuario", usuario);
                    EstudioRepository service = new EstudioRepository();
                    Estudio EstudioLigado = service.GetPorUserManager(usuario.Id);
                    Session.Add("SesionDeEstudio", EstudioLigado);
                    Response.Redirect("MiProfile.aspx", false);
                }
                else
                {
                    LabelError.Text = "Contraseña o email incorrectos, vuelva a intentarlo";
                    LabelError.Visible = true;

                }


            }
        }
    }
}
