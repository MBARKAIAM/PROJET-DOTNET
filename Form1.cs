using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXERCICE_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCliquez_Click(object sender, EventArgs e)
        {

            // On récupère le texte saisi dans la TextBox
            string nomPrenom = textBox1.Text;

            // On réécrit dans la TextBox : bienvenue + nom saisi
            textBox1.Text = "bienvenue " + nomPrenom;
        }

        private void btnFin_Click(object sender, EventArgs e)
        {
            // Ferme l'application
            this.Close();
        }
    }
}
