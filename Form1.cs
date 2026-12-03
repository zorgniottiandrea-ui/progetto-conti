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
        string[] Nome = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
        string[] Numero = { "11264", "99780", "00342", "03419", "34562", "09887", "02341" };
        int[] Saldo = { 11534, -2345, 3451, 127, 45673, -13, 3452 };


        public Form1()
        {
            InitializeComponent();

        }

        public object Nomi { get; private set; }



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

        private void btn_4_Click(object sender, EventArgs e)
        {
            string[] Nome = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
            int[] Saldo = { 11534, -2345, 3451, 127, 45673, -13, 3452 };

            lst_contiN.Items.Clear();

            for (int i = 0; i < Saldo.Length; i++)
            {
                if (Saldo[i] < 0)
                {
                    lst_contiN.Items.Add(Nome[i]);
                }
            }

        }

        private void btn_5_Click(object sender, EventArgs e)
        {
            string[] Nome = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
            int[] Saldo = { 11534, -2345, 3451, 127, 45673, -13, 3452 };

            lst_contiP.Items.Clear();

            int max = Saldo[0];
            int posMax = 0;

            for (int i = 1; i < Saldo.Length; i++)
            {
                if (Saldo[i] > max)
                {
                    max = Saldo[i];
                    posMax = i;
                }
            }

            lst_contiP.Items.Add(Nome[posMax]);
        }

        private void btn_6_Click(object sender, EventArgs e)
        {
            int[] Saldo = { 11534, -2345, 3451, 127, 45673, -13, 3452 };

            lst_media.Items.Clear();

            double somma = 0;

            for (int i = 0; i < Saldo.Length; i++)
            {
                somma += Saldo[i];
            }

            double media = somma / Saldo.Length;

            lst_media.Items.Add(media.ToString("F2"));


        }

        private void btn_7_Click(object sender, EventArgs e)
        {
            string[] Nome = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
            int[] Saldo = { 11534, -2345, 3451, 127, 45673, -13, 3452 };

            lst_ordineC.Items.Clear();

            for (int i = 0; i < Saldo.Length - 1; i++)
            {
                for (int j = i + 1; j < Saldo.Length; j++)
                {
                    if (Saldo[i] > Saldo[j])
                    {
                        int tempSaldo = Saldo[i];
                        Saldo[i] = Saldo[j];
                        Saldo[j] = tempSaldo;

                       
                        string tempNome = Nome[i];
                        Nome[i] = Nome[j];
                        Nome[j] = tempNome;
                    }
                }
            }

            
            for (int i = 0; i < Nome.Length; i++)
            {
                lst_ordineC.Items.Add(Nome[i]);
            }

        }

        private void btn_8_Click(object sender, EventArgs e)
        {
            int i = lst_Nome.SelectedIndex;


            if (i != -1)
            {

                MessageBox.Show(Nome[i] + " :  " +Numero[i] + ", " + Saldo[i]);
            }
            else
            {
                MessageBox.Show("Per favore, seleziona prima un cliente dalla lista.");
            }
        }
    }
}
