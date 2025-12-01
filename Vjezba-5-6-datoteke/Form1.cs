using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Vjezba_5_6_datoteke
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSpremi_Click(object sender, EventArgs e)
        {
            string linija;
            linija = txtIme.Text + "|" + txtPrezime.Text;
            StreamWriter sw = new StreamWriter("studenti.txt", true);
            sw.WriteLine(linija);
            sw.Close();
            txtIme.Text = "";
            txtPrezime.Text = "";
            MessageBox.Show("Podaci su spremljeni!");

        }
    }
}
