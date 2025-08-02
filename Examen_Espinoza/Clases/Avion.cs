using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Examen_Espinoza.Clases
{

    using System;

    [Serializable]
    public class Avion
    {
        public int Id { get; set; }
        public string Modelo { get; set; }
        public int Capacidad { get; set; }

        public Avion() { }

        public Avion(int id, string modelo, int capacidad)
        {
            Id = id;
            Modelo = modelo;
            Capacidad = capacidad;
        }
    }
}
