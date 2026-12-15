using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FirstForm
{
    public partial class Form997 : Form
    {
        public Form997()
        {
            InitializeComponent();
        }
        
        Form996 form996;

        public Form997 (Form996 form996)
        {
            InitializeComponent();
            this.form996 = form996;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();

            if (comboBox1.SelectedIndex == 0)
            {
                comboBox2.Items.Add("강남구");
                comboBox2.Items.Add("강북구");
                comboBox2.Items.Add("강동구");
                comboBox2.Items.Add("강서구");
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                comboBox2.Items.Add("성남시");
                comboBox2.Items.Add("광주시");
                comboBox2.Items.Add("수원시");
                comboBox2.Items.Add("고양시");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string address =
                comboBox1.Text + " " +
                comboBox2.Text + " " +
                textBox1.Text;

            form996.UpdataData(address);
            form996.Show();
            Close();
        }
    }
}
