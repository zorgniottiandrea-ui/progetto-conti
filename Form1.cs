using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace progetto_conti
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void btn_1_Click(object sender, EventArgs e)
        {
            string[] Nome = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
            for (int i = 0; i < Nome.Length; i++)
            {
                lst_Nome.Items.Add(Nome[i]);
            }
            btn_1.Enabled = false;
        }

        private void btn_2_Click(object sender, EventArgs e)
        {
            string[] Numero = { "11264", "99780", "00342", "03419", "34562", "09887", "02341" };
            for (int i = 0; i < Numero.Length; i++)
            {
                lst_Numero.Items.Add(Numero[i]);
            }
            btn_2.Enabled = false;

        }


        private void btn_3_Click_1(object sender, EventArgs e)
        {
            string[] Saldo = { "11534", "-2345", "3451", "127", "45673", "-13", "3452" };
            for (int i = 0; i < Saldo.Length; i++)
            {
                lst_Saldo.Items.Add(Saldo[i]);
            }
            btn_3.Enabled = false;
        }
    }
}
