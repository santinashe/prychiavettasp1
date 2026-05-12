using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace pryConectarBDDCHIAVETTA
{
    public partial class frmPrincipal : Form
    {
        private Archivo archivo;

        public frmPrincipal()
        {
            InitializeComponent();
            archivo = new Archivo("Repuestos.txt");

            cmbMarca.Items.Clear();
            cmbMarca.Items.AddRange(new string[] { "A", "B", "C" });
            cmbMarca.SelectedIndex = 0;
            optNacional.Checked = true;

            btnAceptar.Click += BtnAceptar_Click;
            btnCancelar.Click += BtnCancelar_Click;
            btnConsultar.Click += BtnConsultar_Click;

            txtPrecio.KeyPress += TxtPrecio_KeyPress;
        }

        private void TxtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
          
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if ((e.KeyChar == ',' || e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf(',') > -1 || (sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            // validamos
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                cmbMarca.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                MessageBox.Show("Complete todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (archivo.BuscarCodigoRepuesto(txtCodigo.Text.Trim()))
            {
                MessageBox.Show("El código ya existe.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal precio;
            if (!decimal.TryParse(txtPrecio.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out precio))
            {
                MessageBox.Show("Precio inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var rep = new Repuesto
            {
                Codigo = txtCodigo.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Marca = cmbMarca.SelectedItem.ToString(),
                Precio = precio,
                Origen = optImportado.Checked ? "Importado" : "Nacional"
            };

            archivo.GrabarRepuesto(rep);
            MessageBox.Show("Repuesto grabado.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Limpiar();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            txtCodigo.Text = "";
            txtNombre.Text = "";
            txtPrecio.Text = "";
            cmbMarca.SelectedIndex = 0;
            optNacional.Checked = true;
        }

        private void BtnConsultar_Click(object sender, EventArgs e)
        {
            var frm = new frmConsulta(archivo.NombreArchivo);
            frm.ShowDialog();
        }

        private void btnConsultar_Click_1(object sender, EventArgs e)
        {

        }

        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblCodigo_Click(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {

        }

        private void btnAceptar_Click_1(object sender, EventArgs e)
        {

        }

        private void cmbMarca_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
