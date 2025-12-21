using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections;
using System.Collections.Generic;

namespace SistemaDeGestionJuridico.Entidades
{
    public partial class Persona
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Dni { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }

        public int IdEstudio { get; set; }

        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public DateTime FechaAlta { get; set; }
        public List<Informable> Casos { get; set; }



    }
} 
