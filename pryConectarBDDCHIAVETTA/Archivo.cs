using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace pryConectarBDDCHIAVETTA
{
    public class Archivo //se maneja una archivo de texto para guardar los repuestos,
                         //cada línea representa un repuesto con sus campos separados por comas
    {
        public string NombreArchivo { get; set; }

        public Archivo(string nombreArchivo)
        {
            NombreArchivo = nombreArchivo;
        }

        public void GrabarRepuesto(Repuesto repuesto) //utilizamos modo append para agregar al final del archivo sin sobrescribir lo existente
        {
            var path = Path.Combine(System.Windows.Forms.Application.StartupPath, NombreArchivo);
            using (var sw = new StreamWriter(path, true))
            {
                var line = string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4}",//formato csv separado en comas 
                    repuesto.Codigo,
                    repuesto.Nombre,
                    repuesto.Marca,
                    repuesto.Precio,
                    repuesto.Origen);
                sw.WriteLine(line);
            }
        }

        public bool BuscarCodigoRepuesto(string codigo) // buscamos el codigo ingresado en el arch
        {
            var path = Path.Combine(System.Windows.Forms.Application.StartupPath, NombreArchivo);
            if (!File.Exists(path)) return false;

            using (var sr = new StreamReader(path)) //Utilizamos StreamReader para leer el archivo y
                                                    //using para q se ejecute una vz y se cierre el archivo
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
                while ((line = sr.ReadLine()) != null) //recorremos el archivo linea por linea hasta llegar al final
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
            var list = ObtenerRepuestos();
            // ordenamiento burbujs para ordenar la lista por nombre de repuesto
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
