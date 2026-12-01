using System;
using System.Collections.Generic;
using System.Text;

namespace ApiDeployDemo.Domain.Entities
{
    public class Person
    {
        public int Id { get; private set; }
        public string Nombre { get; private set; }
        public string Apellido { get; private set; }

        public Person(int id, string nombre, string apellido)
        {
            Id = id;
            Nombre = nombre;
            Apellido = apellido;
        }
    }
}
