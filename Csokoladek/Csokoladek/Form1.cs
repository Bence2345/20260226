using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Csokoladek
{
    public partial class Form1 : Form
    {
        BindingList<Csokolade> csokolades = new BindingList<Csokolade>();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            csokolades.Clear();
            listBox1.Items.Clear();

            string path = Path.Combine(Application.StartupPath, "csokoladek.csv");

            using (StreamReader sr = new StreamReader(path))
            {
                sr.ReadLine();

                while (!sr.EndOfStream)
                {
                    string[] sor = sr.ReadLine().Split(';');

                    Csokolade c = new Csokolade(
                        sor[0],
                        sor[1],
                        sor[2],
                        int.Parse(sor[3]),
                        double.Parse(sor[4], CultureInfo.InvariantCulture),
                        sor[5].ToLower() == "igen",
                        sor[6].ToLower() == "igen"
                    );

                    csokolades.Add(c);
                }
            }

            listBox1.DataSource = csokolades;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();

            if (f2.ShowDialog() == DialogResult.OK)
            {
                csokolades.Add(f2.UjCsoki);
            }
        }
    }
}
