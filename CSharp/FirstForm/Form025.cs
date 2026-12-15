using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FirstForm
{
    public partial class Form025 : Form
    {
        public Form025()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "C언어 공부를 열심히 합시다.";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label2.Text = "C++ 공부를 열심히 합시다.";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label3.Text = "C# 공부를 열심히 합시다.";
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox2.Image = pictureBox1.Image;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox2.Image = null;
        }

        private void hScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {
            label4.Text = hScrollBar1.Value.ToString();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progressBar1.Value++;
            if(progressBar1.Value == 100)
            {
                timer1.Stop();
            }
            textBox1.Text = progressBar1.Value.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            progressBar1.Value = 0;
        }
    }
}
