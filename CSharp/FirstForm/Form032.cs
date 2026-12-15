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
    public partial class Form032 : Form
    {
        public Form032()
        {
            InitializeComponent();
        }

        private void open_toolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form032 modal = new Form032();

            //modal.ShowDialog();
            //modal.Dispose();

            DialogResult result = modal.ShowDialog();
            if (result == DialogResult.OK)
            {
                MessageBox.Show("OK버튼이 눌러졌습니다.");
            }
            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Yes버튼이 눌러졌습니다.");
            }
            if (result == DialogResult.No)
            {
                MessageBox.Show("No버튼이 눌러졌습니다.");
            }
        }

        private void close_toolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
