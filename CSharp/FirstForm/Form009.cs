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
    public partial class Form009 : Form
    {
        public Form009()
        {
            InitializeComponent();
        }

        string str = "";

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            str += e.KeyChar;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = str;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = "";       // 초기화
            textBox1.Text = "";     // 초기화
            str = "";               // 초기화
        }
    }
}
