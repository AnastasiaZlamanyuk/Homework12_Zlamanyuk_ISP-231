using System;
using System.Windows.Forms;

namespace Homework12_Zlamanyuk_ISP_231
{
    public partial class Form1 : Form
    {
        private int clicks = 0;
        private int time = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            clicks = 0;
            time = 0;
            label2.Text = "Нажатий: 0";
            label1.Text = "Время: 0";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            time += 1;
            label1.Text = $"Время: {time}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Start();
            clicks++;
            label2.Text = $"Нажатий: {clicks}";
        }
    }
}

