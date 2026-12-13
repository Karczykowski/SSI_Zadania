using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SSI_AlgEwolucyjne
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            int n = (int)numericUpDown1.Value;
            double rin = (double)numericUpDown2.Value;
            double rg = (double)numericUpDown3.Value;
            double rl = (double)numericUpDown4.Value;
            int iteracje = (int)numericUpDown5.Value;

            Class2 alg = new Class2();
            var wyniki = alg.GlownyProgram(n, rin, rg, rl, iteracje);

            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            dataGridView1.Columns.Add("i", "Iteracja");
            dataGridView1.Columns.Add("nr", "Osobnik");
            dataGridView1.Columns.Add("x1", "X1");
            dataGridView1.Columns.Add("x2", "X2");
            dataGridView1.Columns.Add("y", "Wynik");

            foreach (var wynik in wyniki)
            {
                dataGridView1.Rows.Add(
                    wynik.i,
                    wynik.nr,
                    Math.Round(wynik.x1, 4),
                    Math.Round(wynik.x2, 4),
                    Math.Round(wynik.y, 6)
                );
            }

            var najlepszy = wyniki[0];

            foreach (var wynik in wyniki)
            {
                if (wynik.y > najlepszy.y)
                    najlepszy = wynik;
            }

            MessageBox.Show(
                "Najlepszy wynik:\n" +
                "x1 = " + najlepszy.x1.ToString("F4") + "\n" +
                "x2 = " + najlepszy.x2.ToString("F4") + "\n" +
                "y = " + najlepszy.y.ToString("F6")
            );
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown4_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown5_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
