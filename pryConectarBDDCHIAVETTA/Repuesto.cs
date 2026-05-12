using System;

namespace pryConectarBDDCHIAVETTA
{
    public class Repuesto
    {
        //mapeo de dts con variables publicas
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Marca { get; set; }
        public decimal Precio { get; set; }
        public string Origen { get; set; }
    }
}
