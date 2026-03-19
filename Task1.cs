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
    public partial class Task1 : Form
    {
        public Task1()
        {
            InitializeComponent();
            label6.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if(textBox1.Text=="" && textBox2.Text == "")
                {
                    throw new Exception("Пустые поля");
                }
                Book b = new Book(textBox1.Text, textBox2.Text, Convert.ToInt32(textBox3.Text));
                label6.Text += b.DisplayInfo() + "\n";
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                MessageBox.Show($"Название: {b.title}, Автор: {b.author}, Год {b.year}");
            }
            catch (Exception ex){
                MessageBox.Show("Некорректный ввод данных");
            }
        }
    }
}
