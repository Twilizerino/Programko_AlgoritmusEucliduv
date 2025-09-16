using System;
using System.Windows.Forms;

namespace Programko_AlgoritmusEucliduv
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            int x, y;
            if (!int.TryParse(textBox1.Text, out x) || x <= 0)
            {
                MessageBox.Show("Zadejte platné první přirozené číslo.");
                return;
            }
            if (!int.TryParse(textBox2.Text, out y) || y <= 0)
            {
                MessageBox.Show("Zadejte platné druhé přirozené číslo.");
                return;
            }

            int puvodniX = x;
            int puvodniY = y;

            while (y != 0)
            {
                int r = x % y;
                x = y;
                y = r;
            }

            label2.Text = $"Největší společný dělitel čísel {puvodniX} a {puvodniY} je: {x}\nAlgoritmus úspěšně dokončen. Výsledek NSD je {x}.";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Volitelné: můžete zde reagovat na změnu textu v textBox1
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            // Volitelné: můžete zde reagovat na změnu textu v textBox2
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Volitelné: můžete zde reagovat na kliknutí na label2
        }

    }
}
