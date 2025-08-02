using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Examen_Espinoza.Clases
{

    [Serializable]
    public class Aeropuerto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Ciudad { get; set; }

        public Aeropuerto() { }

        public Aeropuerto(int id, string nombre, string ciudad)
        {
            Id = id;
            Nombre = nombre;
            Ciudad = ciudad;
        }
    }
}
