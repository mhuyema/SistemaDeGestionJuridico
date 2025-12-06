using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SistemaDeGestionJuridico.Negocio;


namespace Practiacc4
{
    public partial class VistaDeData : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Clientes"] == null)
            {
            PersonaService personas = new PersonaService();
            Session.Add("Clientes", personas.listarClientes());
            }

            listarPersona.DataSource = Session["Clientes"];
            //aca le agregas a la gried view el valor de personas
            listarPersona.DataBind();
        }

        protected void listarPersona_SelectedIndexChanged(object sender, EventArgs e)
        {
           var algo = listarPersona.SelectedRow.Cells[1].Text;

        }
    }
}