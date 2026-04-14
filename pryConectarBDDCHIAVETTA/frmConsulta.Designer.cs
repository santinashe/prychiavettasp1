namespace pryConectarBDDCHIAVETTA
{
    partial class frmConsulta
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbMarcaFiltro;
        private System.Windows.Forms.GroupBox groupBoxFiltroOrigen;
        private System.Windows.Forms.RadioButton optNacional;
        private System.Windows.Forms.RadioButton optImportado;
        private System.Windows.Forms.RadioButton optAmbos;
        private System.Windows.Forms.DataGridView dgvRepuestos;
        private System.Windows.Forms.Button btnConsultar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbMarcaFiltro = new System.Windows.Forms.ComboBox();
            this.groupBoxFiltroOrigen = new System.Windows.Forms.GroupBox();
            this.optAmbos = new System.Windows.Forms.RadioButton();
            this.optImportado = new System.Windows.Forms.RadioButton();
            this.optNacional = new System.Windows.Forms.RadioButton();
            this.dgvRepuestos = new System.Windows.Forms.DataGridView();
            this.btnConsultar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRepuestos)).BeginInit();
            this.groupBoxFiltroOrigen.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbMarcaFiltro
            // 
            this.cmbMarcaFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMarcaFiltro.Location = new System.Drawing.Point(12, 12);
            this.cmbMarcaFiltro.Name = "cmbMarcaFiltro";
            this.cmbMarcaFiltro.Size = new System.Drawing.Size(121, 21);
            this.cmbMarcaFiltro.TabIndex = 0;
            // 
            // groupBoxFiltroOrigen
            // 
            this.groupBoxFiltroOrigen.Controls.Add(this.optAmbos);
            this.groupBoxFiltroOrigen.Controls.Add(this.optImportado);
            this.groupBoxFiltroOrigen.Controls.Add(this.optNacional);
            this.groupBoxFiltroOrigen.Location = new System.Drawing.Point(12, 39);
            this.groupBoxFiltroOrigen.Name = "groupBoxFiltroOrigen";
            this.groupBoxFiltroOrigen.Size = new System.Drawing.Size(300, 50);
            this.groupBoxFiltroOrigen.TabIndex = 1;
            this.groupBoxFiltroOrigen.TabStop = false;
            this.groupBoxFiltroOrigen.Text = "Origen";
            // 
            // optAmbos
            // 
            this.optAmbos.AutoSize = true;
            this.optAmbos.Location = new System.Drawing.Point(6, 19);
            this.optAmbos.Name = "optAmbos";
            this.optAmbos.Size = new System.Drawing.Size(56, 17);
            this.optAmbos.TabIndex = 2;
            this.optAmbos.Text = "Ambos";
            this.optAmbos.UseVisualStyleBackColor = true;
            // 
            // optImportado
            // 
            this.optImportado.AutoSize = true;
            this.optImportado.Location = new System.Drawing.Point(81, 19);
            this.optImportado.Name = "optImportado";
            this.optImportado.Size = new System.Drawing.Size(73, 17);
            this.optImportado.TabIndex = 1;
            this.optImportado.Text = "Importado";
            this.optImportado.UseVisualStyleBackColor = true;
            // 
            // optNacional
            // 
            this.optNacional.AutoSize = true;
            this.optNacional.Location = new System.Drawing.Point(160, 19);
            this.optNacional.Name = "optNacional";
            this.optNacional.Size = new System.Drawing.Size(67, 17);
            this.optNacional.TabIndex = 0;
            this.optNacional.Text = "Nacional";
            this.optNacional.UseVisualStyleBackColor = true;
            // 
            // dgvRepuestos
            // 
            this.dgvRepuestos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRepuestos.Location = new System.Drawing.Point(12, 95);
            this.dgvRepuestos.Name = "dgvRepuestos";
            this.dgvRepuestos.Size = new System.Drawing.Size(600, 300);
            this.dgvRepuestos.TabIndex = 2;
            this.dgvRepuestos.Columns.Add("Codigo", "Código");
            this.dgvRepuestos.Columns.Add("Nombre", "Nombre");
            this.dgvRepuestos.Columns.Add("Marca", "Marca");
            this.dgvRepuestos.Columns.Add("Origen", "Origen");
            this.dgvRepuestos.Columns.Add("Precio", "Precio");
            // 
            // btnConsultar
            // 
            this.btnConsultar.Location = new System.Drawing.Point(538, 12);
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(75, 23);
            this.btnConsultar.TabIndex = 3;
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.UseVisualStyleBackColor = true;
            // 
            // frmConsulta
            // 
            this.ClientSize = new System.Drawing.Size(634, 411);
            this.Controls.Add(this.btnConsultar);
            this.Controls.Add(this.dgvRepuestos);
            this.Controls.Add(this.groupBoxFiltroOrigen);
            this.Controls.Add(this.cmbMarcaFiltro);
            this.Name = "frmConsulta";
            this.Text = "Autocor - Consulta";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRepuestos)).EndInit();
            this.groupBoxFiltroOrigen.ResumeLayout(false);
            this.groupBoxFiltroOrigen.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
