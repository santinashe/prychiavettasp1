using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace pryConectarBDDCHIAVETTA
{
    public class Archivo
    {
        public string NombreArchivo { get; set; }

        public Archivo(string nombreArchivo)
        {
            NombreArchivo = nombreArchivo;
        }

        public void GrabarRepuesto(Repuesto repuesto)
        {
            var path = Path.Combine(System.Windows.Forms.Application.StartupPath, NombreArchivo);//combinamos ruta+nomarchi=rutacompleta del archivo
            using (var sw = new StreamWriter(path, true))//agregamos datos sin borrar lo existente,
            {
                var line = string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4}", 
                    repuesto.Codigo,
                    repuesto.Nombre,
                    repuesto.Marca,
                    repuesto.Precio,
                    repuesto.Origen);
                sw.WriteLine(line);
            }
        }

        public bool BuscarCodigoRepuesto(string codigo)
        {
            var path = Path.Combine(System.Windows.Forms.Application.StartupPath, NombreArchivo);
            if (!File.Exists(path)) return false; //verifica

            using (var sr = new StreamReader(path)) //abre
            {
                string line;//lee l+l
                while ((line = sr.ReadLine()) != null)
                {
                    var parts = line.Split(',');
                    if (parts.Length > 0 && parts[0] == codigo) return true;//ok
                }
            }

            return false;//no ok
        }

        public List<Repuesto> ObtenerRepuestos()
        {
            var list = new List<Repuesto>();
            var path = Path.Combine(System.Windows.Forms.Application.StartupPath, NombreArchivo);//ruta
            if (!File.Exists(path)) return list;//si es v o f

            using (var sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null) //recorremos 
                {
                    var parts = line.Split(',');//separamos cada linea por comas y obtenemos un array de partes
                    if (parts.Length >= 5)
                    {
                        decimal precio;
                        decimal.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out precio);//intentamos convertir el precio a decimal, si falla se asigna 0
                        var r = new Repuesto
                        {
                            Codigo = parts[0],
                            Nombre = parts[1],
                            Marca = parts[2],
                            Precio = precio,
                            Origen = parts[4]
                        };
                        list.Add(r);
                    }
                }
            }

            return list;
        }

        public List<Repuesto> ObtenerRepuestosOrdenados()
        {
            var list = ObtenerRepuestos();//recore, comp , devuelv
            list.Sort((a, b) => string.Compare(a.Nombre, b.Nombre, StringComparison.CurrentCulture));
            return list;
        }
    }
}
