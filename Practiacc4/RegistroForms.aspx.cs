using SistemaDeGestionJuridico.Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SistemaDeGestionJuridico.Entidades;
using System.ComponentModel;

namespace Practiacc4
{
    public partial class RegistroForms : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }


        protected void EnviarLogin_Click1(object sender, EventArgs e)
        {
            UserRepository service = new UserRepository();
            string Email = emailtext.Text;
            string pass = passingresada.Text;

            User usuario = new User(Email, pass);
            Session.Add("usuario", usuario);
            service.Registrarusuario(usuario);
            Response.Redirect("C:\\Users\\PC\\source\\repos\\Practiacc4\\Practiacc4\\Paginas\\Default.aspx", false);
        }
    }
}