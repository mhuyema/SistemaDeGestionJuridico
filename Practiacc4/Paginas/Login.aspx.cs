using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Web

{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }


        protected void BotonEntra_Click(object sender, EventArgs e)
        {
            string user = Email.Text;
            string pass = textPassword.Text;
            RespuestaAcontraseña.Text = "hola pepe has sido hackeado tu contraseña es: " + pass;
            Session.Add("Contraseña", pass);
            Session.Add("Email", user);
            Response.Redirect("Default.aspx", false);
        }
    }
}