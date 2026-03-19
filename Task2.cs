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
    public partial class Task2 : Form
    {
        BankAccount ba = new BankAccount("ijogisjrtoi4598y");
        public Task2()
        {
            InitializeComponent();
            label5.Text = $"Счёт = {ba.balance}\n";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                try
                {
                    double amount = Convert.ToDouble(textBox1.Text);
                    if (amount < 0)
                    {
                        throw new Exception("отрицательное число");
                    }
                    label5.Text += ba.Deposit(amount) + "\n";
                    textBox1.Text = "";
                }
                catch (Exception ex) {
                    MessageBox.Show("Проверьте корректность ввода");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox2.Text != "")
            {
                try
                {
                    double amount = Convert.ToDouble(textBox2.Text);
                    if (amount < 0)
                    {
                        throw new Exception("отрицательное число");
                    }
                    label5.Text += ba.Withdraw(amount) + "\n";
                    textBox2.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Проверьте корректность ввода");
                }
            }
        }
    }
}
