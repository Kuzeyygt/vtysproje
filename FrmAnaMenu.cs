using System;
using System.Windows.Forms;

namespace aedbc
{
    public partial class FrmAnaMenu : Form
    {
        public FrmAnaMenu()
        {
            InitializeComponent();
        }

        private void btnPersonel_Click(object sender, EventArgs e)
        {
            FrmPersonel frm = new FrmPersonel();
            frm.ShowDialog();
        }

        private void btnUzayAraci_Click(object sender, EventArgs e)
        {
            FrmUzayAraci frm = new FrmUzayAraci();
            frm.ShowDialog();
        }

        private void btnGorev_Click(object sender, EventArgs e)
        {
            FrmGorev frm = new FrmGorev();
            frm.ShowDialog();
        }

        private void btnMalzeme_Click(object sender, EventArgs e)
        {
            FrmMalzeme frm = new FrmMalzeme();
            frm.ShowDialog();
        }

        private void btnGuvenlikKaydi_Click(object sender, EventArgs e)
        {
            FrmGuvenlikKaydi frm = new FrmGuvenlikKaydi();
            frm.ShowDialog();
        }

        private void btnPerformans_Click(object sender, EventArgs e)
        {
            FrmPerformans frm = new FrmPerformans();
            frm.ShowDialog();
        }

        private void btnGorevRaporu_Click(object sender, EventArgs e)
        {
            FrmGorevRaporu frm = new FrmGorevRaporu();
            frm.ShowDialog();
        }

        private void btnAracBakim_Click(object sender, EventArgs e)
        {
            FrmAracBakim frm = new FrmAracBakim();
            frm.ShowDialog();
        }

        private void FrmAnaMenu_Load(object sender, EventArgs e)
        {

        }
    }
}

