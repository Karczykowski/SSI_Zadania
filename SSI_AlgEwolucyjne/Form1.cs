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
                "x = " + ostatni.x.ToString("F4") + "\n" +
                "y = " + ostatni.y.ToString("F6")
            );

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
    }
}
