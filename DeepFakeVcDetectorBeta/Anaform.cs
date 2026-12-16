using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DeepFakeVcDetectorBeta.Formlar;

namespace DeepFakeVcDetectorBeta
{
    public partial class Anaform : Form
    {
        string secilenDosyaYolu = "";
        public Anaform()
        {
            InitializeComponent();
        }

        private void pnlUstBar_Paint(object sender, PaintEventArgs e)
        {
            BackColor = ColorTranslator.FromHtml("#1E293B");
        }

        private void btnAyarlar_Click(object sender, EventArgs e)
        {
            frmAyarlar ayarlar = new frmAyarlar();
            ayarlar.ShowDialog();
        }

        private void txtDosyaYukle_Click(object sender, EventArgs e)
        {
       
            openFileDialog1.Title = "Bir Dosya Seçin";
            openFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop); 
            openFileDialog1.Filter = "Tüm Dosyalar (*.*)|*.*|Metin Dosyaları (*.txt)|*.txt|Resim Dosyaları (*.jpg;*.png)|*.jpg;*.png";
            openFileDialog1.FilterIndex = 1;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {

                string secilenDosyaYolu = openFileDialog1.FileName;

                string dosyaAdi = openFileDialog1.SafeFileName;

                txtDosyaYukle.Text = secilenDosyaYolu;
            }       
        }
    }
}
