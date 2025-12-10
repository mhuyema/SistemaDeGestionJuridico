using SistemaDeGestionJuridico.Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SistemaDeGestionJuridico.Entidades;

namespace Practiacc4
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void EnviarLogin_Click(object sender, EventArgs e)
        {

            UserRepository ServiceUser = new UserRepository();
            User usuario = new User(emailText.Text,passText.Text); 
            
            if (ServiceUser.IniciarSesion(usuario)) 
            {
                Session.Add("usuario", usuario);
                Response.Redirect("C:\\Users\\PC\\source\\repos\\Practiacc4\\Practiacc4\\FormsEmpleado.aspx", false);
                    }

        }
    }
}