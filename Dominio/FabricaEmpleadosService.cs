using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using SistemaDeGestionJuridico.Entidades;

namespace SistemaDeGestionJuridico.Negocio
{



    public class FabricaEmpleadosService
    {



        public void CompletaDatos(Empleado empleado)
        {
            switch ((EstrategiaNombres)empleado.IdCategoria)
            {

                case EstrategiaNombres.JUNIOR:
                    CategoriaJunior categoria = new CategoriaJunior();
                    categoria.NombreDeJerarquia = EstrategiaNombres.JUNIOR;
                    categoria.Sueldo = 50000;
                    categoria.IdCategoria = empleado.IdCategoria;
                    empleado.CategoriaEmpleado = categoria;
                    break;
                case EstrategiaNombres.SEMISENIOR:
                    CategoriaSemiSenior categoria2 = new CategoriaSemiSenior();
                    categoria2.NombreDeJerarquia = EstrategiaNombres.SEMISENIOR;
                    categoria2.IdCategoria = empleado.IdCategoria;
                    categoria2.Sueldo = 60000;
                    empleado.CategoriaEmpleado = categoria2;
                    break;
                case EstrategiaNombres.SENIOR:
                    CategoriaSenior categoria3 = new CategoriaSenior();
                    categoria3.NombreDeJerarquia = EstrategiaNombres.SENIOR;
                    categoria3.Sueldo = 100000;
                    categoria3.IdCategoria = empleado.IdCategoria;

                    empleado.CategoriaEmpleado = categoria3;
                    break;

                default:
                    throw new Exception("Categoría desconocida");


            }

            if (Enum.IsDefined(typeof(Areas), empleado.IdArea))
            {
                empleado.Area = (Areas)empleado.IdArea;
            }
            else
            {
                throw new Exception("Area desconocida");
            }


        }
       

        public Empleado RecuperarEmpleado(int id)
        {


            EmpleadoRepository recuperador = new EmpleadoRepository();
            Empleado empleado = recuperador.Get(id);
            CompletaDatos(empleado);
            return empleado;

        }

        public List <Empleado> RecuperarTodosPorIdEstudio(int id)
        {
            EmpleadoRepository service = new EmpleadoRepository();
            List <Empleado> empleados = service.ObtenerTodosAPartirDelEstudio(id);



            return empleados;
        }
    }
}
