using System;

namespace pryConectarBDDCHIAVETTA
{
    public class Repuesto
    {
        // variables publicas para mapear con la base de datos y utilizamos get y set para poder get para tomar y set para asignar valores
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Marca { get; set; }
        public decimal Precio { get; set; }
        public string Origen { get; set; }
    }
}
