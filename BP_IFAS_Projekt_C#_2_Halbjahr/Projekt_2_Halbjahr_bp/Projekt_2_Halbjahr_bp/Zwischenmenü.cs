using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Globalization;

namespace Projekt_2_Halbjahr_bp
{
    public partial class Zwischenmenü : Form
    {
        bool ad_op;
        public Zwischenmenü(bool admin_op)
        {
            InitializeComponent();
            this.Icon = new Icon("lohn.ico");
            StartPosition = FormStartPosition.CenterScreen;

            ad_op = admin_op;
        }

        private void BEN_KONFI_Click(object sender, EventArgs e)
        {
            KGBenutzer kgbnutzer = new KGBenutzer(ad_op);
            this.Hide();
            kgbnutzer.FormClosed += (s, args) => this.Show();
            kgbnutzer.Show();
        }

        private void LOHNAB_Click(object sender, EventArgs e)
        {
            Lohnabrechnung lohnabrechnung = new Lohnabrechnung();
            this.Hide();
            lohnabrechnung.FormClosed += (s, args) => this.Show();
            lohnabrechnung.Show();
        }

        private void LOGIN_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
