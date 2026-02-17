using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrimeThreadApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool IsPrime(int number)
        {
            if (number < 2)
                return false;

            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }

        private void CalculatePrimes(int maxNumber, ListBox targetListBox)
        {
            for (int i = 2; i <= maxNumber; i++)
            {
                if (IsPrime(i))
                {
                    targetListBox.Invoke((MethodInvoker)(() =>
                    {
                        targetListBox.Items.Add(i);
                    }));
                }
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int number))
                return;

            listBox1.Items.Clear();

            button1.Enabled = false;

            Thread thread1 = new Thread(() =>
            {
                CalculatePrimes(number, listBox1);

                button1.Invoke((MethodInvoker)(() =>
                {
                    button1.Enabled = true;
                }));
            });

            thread1.IsBackground = true;
            thread1.Start();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox2.Text, out int number))
                return;

            listBox2.Items.Clear();

            button2.Enabled = false;

            Thread thread2 = new Thread(() =>
            {
                CalculatePrimes(number, listBox2);

                button2.Invoke((MethodInvoker)(() =>
                {
                    button2.Enabled = true;
                }));
            });

            thread2.IsBackground = true;
            thread2.Start();
        }

    }
}
