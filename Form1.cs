using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace paczka_stolarczuk
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


 

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                pictureBox1.Image = Properties.Resources.pocztowka__1_;
                label1.Text = "Cena: 1 zł";
            }
            else if (radioButton2.Checked)
            {
                pictureBox1.Image = Properties.Resources.list__1_;
                label1.Text = "Cena: 1,5 zł";
            }
            else if (radioButton3.Checked)
            {
                pictureBox1.Image = Properties.Resources.paczka__1_;
                label1.Text = "Cena: 10 zł";
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            bool czyCyfra = int.TryParse(textBox2.Text, out int result);
            if (!czyCyfra)
            {
                label6.Visible = true;
                label6.Text = "Kod pocztowy powinien się składać z samych cyfr";
            }
            else if (textBox2.Text.Length != 5)
            {
                label6.Visible = true;
                label6.Text = "Nieprawidłowa liczba cyfr w kodzie pocztowym";
            }
            else
            {
                label6.Visible = true;
                label6.Text = "Dane przesyłki zostały wprowadzone";
            }
        }
    }
}
