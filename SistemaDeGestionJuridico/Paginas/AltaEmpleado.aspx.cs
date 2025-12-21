using Antlr.Runtime;
using SistemaDeGestionJuridico.Datos;
using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaDeGestionJuridico.Paginas
{
    public partial class AltaEmpleado : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["usuario"] == null)
            {
                Response.Redirect("Login.aspx", false);
            }
        }

        protected void DarDeAlta_Click(object sender, EventArgs e)
        {
            if (Session["SesionDeEstudio"] != null)
            {

                Estudio est = (Estudio)Session["SesionDeEstudio"];
                if (Session["usuario"] != null)
                {
                    User usuarioARegistrar = (User)Session["usuario"];
                    Empleado NuevoEmpleado = new Empleado();
                    string nombre = NombreEmpleado.Text;
                    string apellido = ApellidoEmpleado.Text;
                    Int32.TryParse(Categorias.SelectedValue, out int CategoriaID);
                    Int32.TryParse(Area.SelectedValue, out int AreaID);
                    string direccion = DireccionEmpleado.Text;

                    NuevoEmpleado.Nombre = nombre;
                    NuevoEmpleado.Apellido = apellido;
                    NuevoEmpleado.IdArea = AreaID;
                    NuevoEmpleado.Direccion = direccion;
                    NuevoEmpleado.Telefono = Telefono.Text;
                    NuevoEmpleado.Dni = DNI.Text;
                    NuevoEmpleado.IdCategoria = CategoriaID;
                    NuevoEmpleado.Email = usuarioARegistrar.Usuario;
                    NuevoEmpleado.Iduser = usuarioARegistrar.Id;
                    NuevoEmpleado.FechaAlta = DateTime.Now;
                    NuevoEmpleado.IdEstudio = est.IdEstudio;
                    EmpleadoRepository service = new EmpleadoRepository();
                    NuevoEmpleado.Id = service.Guardar(NuevoEmpleado);
                    NuevoEmpleado.Sueldo =Convert.ToInt32(Sueldo.Text);


                    Response.Redirect("MiProfile.aspx", false);
                }
                else
                {

                    Response.Redirect("Login.apsx", false);
                }






            }
        }
    }
}