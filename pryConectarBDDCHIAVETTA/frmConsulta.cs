using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace pryConectarBDDCHIAVETTA
{
    public partial class frmConsulta : Form
    {
        private Archivo archivo;

        public frmConsulta(string nombreArchivo)
        {
            InitializeComponent();
            archivo = new Archivo(nombreArchivo);

            cmbMarcaFiltro.Items.Clear();
            cmbMarcaFiltro.Items.AddRange(new string[] { "A", "B", "C" });
            cmbMarcaFiltro.SelectedIndex = 0;
            optAmbos.Checked = true;

            btnConsultar.Click += BtnConsultar_Click;
        }

        private void BtnConsultar_Click(object sender, EventArgs e)
        {
            var lista = archivo.ObtenerRepuestosOrdenados();

            // Filter by marca
            var marcaSel = cmbMarcaFiltro.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(marcaSel))
            {
                lista = lista.Where(r => r.Marca == marcaSel).ToList();
            }

            // Filter by origen
            if (optNacional.Checked)
                lista = lista.Where(r => r.Origen == "Nacional").ToList();
            else if (optImportado.Checked)
                lista = lista.Where(r => r.Origen == "Importado").ToList();

            // Load to grid
            dgvRepuestos.Rows.Clear();
            foreach (var r in lista)
            {
                dgvRepuestos.Rows.Add(r.Codigo, r.Nombre, r.Marca, r.Origen, r.Precio.ToString(CultureInfo.InvariantCulture));
            }
        }
    }
}
