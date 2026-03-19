using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectAndDevelopPP6
{
    public partial class Task3 : Form
    {
        Point p1 = new Point(0, 0);
        Point p2;
        public Task3()
        {
            InitializeComponent();
            label4.Text = p1.PrintCoordinates() + "\n";
            label5.Text = p2.PrintCoordinates() + "\n";
            p2 = p1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                p1.Move(Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text));
                label4.Text += p1.PrintCoordinates()+"\n";
                textBox1.Text = "";
                textBox2.Text = "";
            }
            catch (Exception ex) {
                MessageBox.Show("Введите правильные значения");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                p2.Move(Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text));
                label5.Text += p2.PrintCoordinates() + "\n";
                textBox1.Text = "";
                textBox2.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Введите правильные значения");
            }
        }
    }
}
