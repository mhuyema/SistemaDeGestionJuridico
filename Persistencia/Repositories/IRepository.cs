using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Datos
{
    public  interface IRepository<T>
    {
        T Get(int id);
        void Guardar(T entity);

        void Borrar(int id);

        void Modificar(T entity);

        List<T> ObtenerTodos();
   
    
    }
}
