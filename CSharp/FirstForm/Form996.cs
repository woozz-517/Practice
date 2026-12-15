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
    public partial class Form996 : Form
    {
        public Form996()
        {
            InitializeComponent();
        }

        public void UpdataData(string data)
        {
            textBox1.Text = data;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form997 form997 = new Form997(this);
            form997.Show();
        }
    }
}
