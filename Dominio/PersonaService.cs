using System.Collections.Generic;
using SistemaDeGestionJuridico.Entidades;
using SistemaDeGestionJuridico.Datos;


namespace SistemaDeGestionJuridico.Negocio
{
    public class PersonaService
    {
        private List<Persona> clientes;


        public void GuardarCliente(Persona nuevo)
        {
            PersonaRepository db = new PersonaRepository();
            db.Guardar(nuevo);
        }

        public List<Persona> listarClientes()
        {
            PersonaRepository db = new PersonaRepository();
            List<Persona> personasEnBase = db.ObtenerTodos();

            return personasEnBase;
        }

    }
}