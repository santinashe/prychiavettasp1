using System;
using System.Windows.Forms;

namespace pryConectarBDDCHIAVETTA
{
    public partial class frmInicio : Form
    {
        public frmInicio()
        {
            InitializeComponent();
            //sobrecarga de eventos
            btnIngreso.Click += BtnIngreso_Click;
            btnConsulta.Click += BtnConsulta_Click;
        }

        private void BtnIngreso_Click(object sender, EventArgs e)
        {
           
        }

        private void BtnConsulta_Click(object sender, EventArgs e)
        {
         
        }

        private void btnConsulta_Click_1(object sender, EventArgs e)
        {
             var frm = new frmConsulta("Repuestos.txt");
            frm.ShowDialog();
        }

        private void btnIngreso_Click_1(object sender, EventArgs e)
        {
           var frm = new frmPrincipal();
            frm.ShowDialog();    
        }

        private void frmInicio_Load(object sender, EventArgs e)
        {

        }
    }
}
