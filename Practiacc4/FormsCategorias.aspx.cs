using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SistemaDeGestionJuridico.Datos;

namespace Practiacc4
{
    public partial class FormsCategorias : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void EnviarFormulario_Click(object sender, EventArgs e)
        {
            int.TryParse(Sueldo.Text, out int  sueldo);
            int.TryParse(ListaDeCategorias.SelectedValue, out int idCategoria);

            EstrategiaNombres estrategia = (EstrategiaNombres)idCategoria;

            CategoriasRepository repository = new CategoriasRepository();

            switch (estrategia)
            {
                case EstrategiaNombres.JUNIOR:
                    repository.Guardar(new CategoriaJunior { Sueldo = sueldo });
                    break;

                case EstrategiaNombres.SEMISENIOR:
                    repository.Guardar(new CategoriaSemiSenior { Sueldo = sueldo });
                    break;

                case EstrategiaNombres.SENIOR:
                    repository.Guardar(new CategoriaSenior { Sueldo = sueldo });
                    break;
            }
        }
    }
}