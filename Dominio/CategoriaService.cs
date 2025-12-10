using SistemaDeGestionJuridico.Datos;
using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class CategoriaService
    {
        public List<string> listarCategorias()
        {
            CategoriasRepository DB = new CategoriasRepository();
            List<string> Categorias = DB.ObtenerNombres();

            return Categorias;
        }

        public void GuardarCategoria(ICategoria nuevo)
        {
            CategoriasRepository repository = new CategoriasRepository();
            repository.Guardar(nuevo);
        }
    }
}
