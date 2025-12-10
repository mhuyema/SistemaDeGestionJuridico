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
                    empleado.CategoriaEmpleado = categoria;
                    break;
                case EstrategiaNombres.SEMISENIOR:
                    CategoriaSemiSenior categoria2 = new CategoriaSemiSenior();
                    empleado.CategoriaEmpleado = categoria2;
                    break;
                case EstrategiaNombres.SENIOR:
                    CategoriaSenior categoria3 = new CategoriaSenior();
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
    }
}
