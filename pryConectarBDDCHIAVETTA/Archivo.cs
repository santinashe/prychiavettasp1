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
            var path = Path.Combine(System.Windows.Forms.Application.StartupPath, NombreArchivo);
            using (var sw = new StreamWriter(path, true))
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
            if (!File.Exists(path)) return false;

            using (var sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    var parts = line.Split(',');
                    if (parts.Length > 0 && parts[0] == codigo) return true;
                }
            }

            return false;
        }

        public List<Repuesto> ObtenerRepuestos()
        {
            var list = new List<Repuesto>();
            var path = Path.Combine(System.Windows.Forms.Application.StartupPath, NombreArchivo);
            if (!File.Exists(path)) return list;

            using (var sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    var parts = line.Split(',');
                    if (parts.Length >= 5)
                    {
                        decimal precio;
                        decimal.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out precio);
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
            var list = ObtenerRepuestos();
            // Bubble sort by Nombre
            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = 0; j < list.Count - 1 - i; j++)
                {
                    if (string.Compare(list[j].Nombre, list[j + 1].Nombre, StringComparison.CurrentCulture) > 0)
                    {
                        var temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }
            return list;
        }
    }
}
