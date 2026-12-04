using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace array2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public struct ContoBancario
        {
            public string nomeCognome;
            public int numeroConto;
            public int saldoConto;

            
            public ContoBancario(string nomeCognome, int numeroConto, int saldoConto)
            {
                nomeCognome = nomeCognome;
               numeroConto = numeroConto;
                saldoConto = saldoConto;
            }
        }

        
        ContoBancario[] clienti = new ContoBancario[]
        {
            new ContoBancario("ROSSI MARIO", 11264, 11534),
            new ContoBancario("BIANCHI LUIGI", 99780, -2345),
            new ContoBancario("BELLI GIULIA", 00342, 3451),
            new ContoBancario("DOTTI FABIO", 03419, 127),
            new ContoBancario("MERLI GIANNA", 34562, 45673),
            new ContoBancario("ZERI GIULIO", 09887, -13),
            new ContoBancario("BOTTI MARIA", 02341, 3452)
        };


       


        private void btn_n2_Click(object sender, EventArgs e)
        {

            int numeroCercato = int.Parse(txt_n2.Text);
            bool trovato = false;
            for (int i = 0; i < numeroConto.Length; i++)
            {
                if (numeroConto[i] == numeroCercato)
                {
                    lbl_n9.Text = saldoConto[i].ToString();
                    lbl_n8.Text = nomeCognome[i];

                    trovato = true;
                }
            }
            if (trovato == false)
            {
                lbl_n9.Text = " mumero di conto non esisste";
                lbl_n8.Text = "";
            }
        }

        private void btn_n1_Click(object sender, EventArgs e)
        {
            int[] saldoConto = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            string[] nomeCognome = { "rossi mario", "bianchi luigi", "belli giulia", "dotti fabio", "merli gianna", "zeri giulio", "botti maria" };
            int[] numeroconto = { 11264, 99780, 00342, 03419, 34562, 09887, 02341 };
            string numCercato = txt_n1.Text;
            bool trovato = false;
            for (int i = 0; i < nomeCognome.Length; i++)
            {
                if (nomeCognome[i].Equals(numCercato, StringComparison.OrdinalIgnoreCase))
                {
                    lbl_n6.Text = "numero conto" + numeroConto[i];

                    lbl_n7.Text = "saldo" + saldoConto[i].ToString();
                    trovato = true;
                }
            }
            if (trovato == false)
            {
                lbl_n6.Text = " cliente non esistente";
                lbl_n7.Text = "";
            }

        }

        private void btn_n3_Click(object sender, EventArgs e)
        {
            string[] nomeCognome = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
            int[] saldoConto = { 11534, -2345, 3451, 127, 45673, -13, 3452 };

            
            lbl_n10.Text = "";

            for (int i = 0; i < saldoConto.Length; i++)
            {
                
                if (saldoConto[i] < 0)
                {
                    
                    lbl_n10.Text += nomeCognome[i] + "\n";
                }
            }
        }

        private void btn_n4_Click(object sender, EventArgs e)
        {
            string[] nomeCognome = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
            int[] saldoConto = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            
            int max= saldoConto[0];
            int indicemax = 0;
            for (int i = 0;i < saldoConto.Length;i++)
            {
                if (saldoConto[i]>max )
                {
                    max=saldoConto[i];
                    indicemax = i;
                }
            }lbl_n11.Text = nomeCognome[indicemax].ToString();
        }

        private void btn_n5_Click(object sender, EventArgs e)
        {
            int[] saldoConto = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            int tot = 0;
            float mediaSaldi;
            string[] nomeCognome = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
            for(int i=0; i< saldoConto.Length;i++)
            {
                tot += saldoConto[i];
            }
            mediaSaldi=(float)tot/saldoConto.Length;
            lbl_n12.Text=mediaSaldi.ToString();
        }

        private void btn_n6_Click(object sender, EventArgs e)
        {
            double[] saldoConto = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            string[] nomeCognome = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
            string[] numeroConto = { "11264, 99780, 00342, 03419, 34562, 09887, 02341" };
            string[]nomCopia=(string[])nomeCognome.Clone();
            double[] saldiCopia=(double[])saldoConto.Clone();
            for(int i=0;i< saldiCopia.Length; i++)
            {
                for(int j = i + 1; j < saldiCopia.Length;j++)
                {
                    if (saldiCopia[i] > saldiCopia[j])
                    {
                        double tempoSaldo=saldiCopia[i];
                        saldiCopia[i]=saldiCopia[j];
                        saldiCopia[j]=tempoSaldo;

                        string tempCognome = nomCopia[i];
                       nomCopia[i] = nomCopia[j];
                        nomCopia[j] = tempCognome;
                    }
                }
            }lbl_n13.Text = "";
            for (int i = 0; i < nomCopia.Length; i++)
            {
                lbl_n13.Text += nomCopia[i].ToString()+"\n";
            }


        }

        private void btn_liste_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 7; i++)
            {
                listBox1.Items.Add(nomeCognome[i]);
                listBox2.Items.Add(numeroConto[i]);
                listBox3.Items.Add(saldoConto[i]);
            }
        }
    }
}


