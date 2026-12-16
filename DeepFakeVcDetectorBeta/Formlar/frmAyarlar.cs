using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeepFakeVcDetectorBeta.Formlar
{
    public partial class frmAyarlar : Form
    {
        public frmAyarlar()
        {
            InitializeComponent();
        }

        private void tbEsikDegeri_ValueChanged(object sender, EventArgs e)
        {
            lblEsikOrani.Text = $"%{tbEsikDegeri.Value}";
        }

        private void frmAyarlar_Load(object sender, EventArgs e)
        {
            cmbMikrofonAyari.SelectedItem = "Varsayılan Cihaz";
            cmbSesKayitSure.SelectedItem = "30 Saniye";
        }
    }
}
