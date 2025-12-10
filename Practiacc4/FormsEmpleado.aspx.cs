using SistemaDeGestionJuridico.Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SistemaDeGestionJuridico.Entidades;
using SistemaDeGestionJuridico.Datos;

namespace Practiacc4
{
    public partial class FormsEmpleado : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack) {
                CategoriasRepository categorias = new CategoriasRepository();
                ListaDeCategorias.DataSource = categorias.ObtenerNombres();
                ListaDeCategorias.DataBind();

            }
        }

        protected void EnviarFormulario_Click(object sender, EventArgs e)
        {
            EmpleadoService service = new EmpleadoService();
            Empleado empleado = new Empleado();

            {
                empleado.Nombre = Nombre.Text;
                empleado.Apellido = Apellido.Text;
                empleado.Direccion = Direccion.Text;
                empleado.Email = email1.Text;
                empleado.Dni = Convert.ToInt32(DNI.Text);


                service.GuardarEmpleado(empleado);


            }
        }
    }
}