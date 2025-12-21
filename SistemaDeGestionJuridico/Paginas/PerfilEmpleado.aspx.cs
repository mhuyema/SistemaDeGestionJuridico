using SistemaDeGestionJuridico.Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SistemaDeGestionJuridico.Entidades;

namespace SistemaDeGestionJuridico.Paginas
{
    public partial class PerfilEmpleado : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["usuario"] != null)
            {


                if (!IsPostBack)
                {
                    if (Session["idObtenido"] != null)
                    {
                        int idEmpleado = Convert.ToInt32(Session["IdObtenido"].ToString());

                        FabricaEmpleadosService service = new FabricaEmpleadosService();
                        Empleado emp = service.RecuperarEmpleado(idEmpleado);

                        if (emp != null)
                        {
                            Nombre.Text = emp.Nombre;
                            Dni.Text = emp.Dni;
                            Telefono.Text = emp.Telefono;
                            email.Text = emp.Email;
                            Apellido.Text = emp.Apellido;
                            Direccion.Text = emp.Direccion;
                            Categoria.Text = emp.CategoriaEmpleadoNombre;
                            SueldoActual.Text = emp.Sueldo.ToString();
                            AreaLaboral.Text = emp.NombreArea;


                        }
                    }
                    else
                    {
                        Response.Redirect("ListaEmpleados.aspx");
                    }
                }

            }
            else { Response.Redirect("Login.aspx", false); }
        }
    }
}