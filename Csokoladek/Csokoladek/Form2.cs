using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Csokoladek
{
    public partial class Form2 : Form
    {
        public Csokolade UjCsoki { get; private set; }

        public Form2()
        {
            InitializeComponent();

            List<string> kategoriak = new List<string>()
            {
                "Tejcsokoládé",
                "Étcsokoládé",
                "Fehér csokoládé",
                "Praliné",
                "Töltött",
                "Iható csokoládé"
            };

            comboBox1.DataSource = kategoriak;

            comboBox2.Items.Add("true");
            comboBox2.Items.Add("false");

            comboBox3.Items.Add("true");
            comboBox3.Items.Add("false");

            comboBox2.SelectedIndex = 1;
            comboBox3.SelectedIndex = 1;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(textBox1.Text) ||
               string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Kérem töltse ki az összes mezőt!");
                return;
            }
            UjCsoki = new Csokolade(
                textBox1.Text,
                comboBox1.Text,
                textBox2.Text,
                (int)numericUpDown1.Value,
                (double)numericUpDown2.Value,
                comboBox2.Text == "true",
                comboBox3.Text == "true"
            );

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}