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
    public partial class Form013 : Form
    {
        public Form013()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double num1 = double.Parse(textBox1.Text);
            double num2 = double.Parse(textBox2.Text);
            double num3 = double.Parse(textBox3.Text);
            double result = (num1 + num2 + num3) / 3;

            // Format를 사용해서 소숫자리수 조절가능,
            //  {0:0.000} 소수3째자리)
            textBox4.Text = string.Format("{0:0.0}", result);

            //textBox4.Text = string.Format("{0:f1}", result);
            //textBox4.Text = Convert.Tostring(result);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
        }
    }
}
