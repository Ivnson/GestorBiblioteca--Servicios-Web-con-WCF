using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace LibreriaComun
{
    [DataContract]
    public class TLibro
    {
        [DataMember]
        public string ISBN { get; set; }

        [DataMember]
        public string Titulo { get; set; }

        [DataMember]
        public string Autor { get; set; }

        [DataMember]
        public int Anio { get; set; }

        [DataMember]
        public string Pais { get; set; }

        [DataMember]
        public string Idioma { get; set; }

        [DataMember]
        public int NoLibros { get; set; }

        [DataMember]
        public int NoPrestados { get; set; }

        [DataMember]
        public int NoListaEspera { get; set; }
    }
}
