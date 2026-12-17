using progetto_gioco.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace progetto_gioco
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_1_Click(object sender, EventArgs e)
        {

            int numero = rnd.Next(1, 7);
            btn_1.Text = numero.ToString();

            switch (numero)
            {
                case 1:
                    pct_2.Image = Properties.Resources.dice1;
                    break;
                case 2:
                    pct_2.Image = Properties.Resources.dice2;
                    break;
                case 3:
                    pct_2.Image = Properties.Resources.dice3;
                    break;
                case 4:
                    pct_2.Image = Properties.Resources.dice4;
                    break;
                case 5:
                    pct_2.Image = Properties.Resources.dice5;
                    break;
                case 6:
                    pct_2.Image = Properties.Resources.dice6;
                    break;
            }
        }

       

        private void btn_2_Click(object sender, EventArgs e)
        {
            
            int numeroDado = rnd.Next(1, 7);

            
            MessageBox.Show("È uscito: " + numeroDado);

           
            int grandezzaCasella = 30;
            int passo = numeroDado * grandezzaCasella;

           
            if (pct_3.Right + passo <= btn_1.Right)
            {
                pct_3.Left += passo;
            }
            else
            {
                pct_3.Left = btn_1.Right - pct_3.Width;
                btn_1.Enabled = false; 
                
            }
        }

        private void btn_4_Click(object sender, EventArgs e)
        {
            pct_4.Image = Resources.;
        }
    }
}
