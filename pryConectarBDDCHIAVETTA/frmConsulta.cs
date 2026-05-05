using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;

namespace pryConectarBDDCHIAVETTA
{
    public partial class frmConsulta : Form
    {










        // Instancia que maneja la lectura/consulta del archivo de repuestos.
        private Archivo archivo;

        // Constructor del formulario que recibe el nombre del archivo a cargar.
        public frmConsulta(string nombreArchivo)
        {
            InitializeComponent();

            // Crea la instancia de Archivo usando el nombre proporcionado.
            archivo = new Archivo(nombreArchivo);

            // Inicializa el combobox de marcas: limpia, añade opciones y selecciona la primera.
            cmbMarcaFiltro.Items.Clear();
            cmbMarcaFiltro.Items.AddRange(new string[] { "A", "B", "C" });
            cmbMarcaFiltro.SelectedIndex = 0;

            // Selecciona por defecto la opción "Ambos" en los radio buttons de origen.
            optAmbos.Checked = true;

            // Suscribe el manejador del botón Consultar al evento Click.
            btnConsultar.Click += BtnConsultar_Click;
        }

        // Manejador del evento Click del botón "Consultar".
        private void BtnConsultar_Click(object sender, EventArgs e)
        {
            // Obtiene la lista de repuestos ya ordenada desde el objeto archivo.
            var lista = archivo.ObtenerRepuestosOrdenados();

            // Filtrado por marca:
            // Obtiene la marca seleccionada en el combobox (puede ser null).
            var marcaSel = cmbMarcaFiltro.SelectedItem?.ToString();

            // Si hay una marca seleccionada (no nula ni vacía), filtra la lista por esa marca.
            if (!string.IsNullOrEmpty(marcaSel))
            {
                // Nota: comparación exacta y sensible a mayúsculas. Para ignorar mayúsculas
                // se podría usar StringComparison.OrdinalIgnoreCase.
                lista = lista.Where(r => r.Marca == marcaSel).ToList();
            }

            // Filtrado por origen:
            // Si está marcada la opción "Nacional", filtra por origen == "Nacional".
            if (optNacional.Checked)
                lista = lista.Where(r => r.Origen == "Nacional").ToList();
            // Si está marcada la opción "Importado", filtra por origen == "Importado".
            else if (optImportado.Checked)
                lista = lista.Where(r => r.Origen == "Importado").ToList();
            // Si está "Ambos" no se aplica filtro adicional.

            // Carga la lista resultante en el DataGridView.
            dgvRepuestos.Rows.Clear(); // Limpia filas previas.

            // Recorre cada repuesto y añade una fila con sus valores.
            foreach (var r in lista)
            {
                // Añade una fila con Código, Nombre, Marca, Origen y Precio formateado.
                // Se usa CultureInfo.InvariantCulture para formatear el número de forma independiente
                // de la cultura del sistema (p. ej. punto como separador decimal).
                dgvRepuestos.Rows.Add(r.Codigo, r.Nombre, r.Marca, r.Origen, r.Precio.ToString(CultureInfo.InvariantCulture));
            }
        }

        private void frmConsulta_Load(object sender, EventArgs e)
        {

        }
    }
}
