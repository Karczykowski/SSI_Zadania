using System.Windows.Forms;

namespace SSI_AlgEwolucyjne
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            double v = (double)numericUpDown1.Value;
            double w = (double)numericUpDown2.Value;
            int i = (int)numericUpDown3.Value;

            Class1 alg = new Class1();
            var wyniki = alg.GlownyProgram(v, w, i);

            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            dataGridView1.Columns.Add("i", "Iteracja");
            dataGridView1.Columns.Add("x", "X");
            dataGridView1.Columns.Add("y", "Y");
            dataGridView1.Columns.Add("v", "Rozrzut");

            foreach (var wynik in wyniki)
            {
                dataGridView1.Rows.Add(
                    wynik.i,
                    Math.Round(wynik.x, 4),
                    Math.Round(wynik.y, 6),
                    Math.Round(wynik.v, 4)
                );
            }

            var ostatni = wyniki[wyniki.Count - 1];

            MessageBox.Show(
                "Najlepszy wynik:\n" +
                "x = " + ostatni.x.ToString("F3") + "\n" +
                "y = " + ostatni.y.ToString("F3")
            );

            RysujWykres(wyniki);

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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void RysujWykres(List<(int i, double x, double y, double v)> wyniki) //generowanie wykresu stworzenie z wspraciem AI
        {
            int szer = pictureBox1.Width;
            int wys = pictureBox1.Height;

            Bitmap obraz = new Bitmap(szer, wys);
            Graphics g = Graphics.FromImage(obraz);

            g.Clear(Color.White);

            // Osie
            g.DrawLine(Pens.Gray, 0, wys / 2, szer - 1, wys / 2);
            g.DrawLine(Pens.Gray, 0, 0, 0, wys - 1);

            // Rysowanie funkcji
            for (int x = 1; x <= 100; x++)
            {
                double y1 = Math.Sin((x - 1) / 10.0) * Math.Sin((x - 1) / 200.0);
                double y2 = Math.Sin(x / 10.0) * Math.Sin(x / 200.0);

                int px1 = (x - 1) * (szer - 1) / 100;
                int px2 = x * (szer - 1) / 100;

                int py1 = wys / 2 - (int)(y1 * wys);
                int py2 = wys / 2 - (int)(y2 * wys);

                g.DrawLine(Pens.Blue, px1, py1, px2, py2);
            }

            // Punkty z kolejnych iteracji
            foreach (var p in wyniki)
            {
                int px = (int)(p.x * (szer - 1) / 100);
                int py = wys / 2 - (int)(p.y * wys);

                g.FillEllipse(Brushes.Red, px - 3, py - 3, 6, 6);
            }

            g.Dispose();

            pictureBox1.Image?.Dispose();
            pictureBox1.Image = obraz;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
