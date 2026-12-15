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
    public partial class Form030 : Form
    {
        public Form030()
        {
            InitializeComponent();
        }

        private void ToolStripCopy_Click(object sender, EventArgs e)
        {
            //lbResult.Text = "복사 되었습니다.";
            MessageBox.Show("복사 되었습니다.");
        }

        private void ToolStripPaste_Click(object sender, EventArgs e)
        {
            //lbResult.Text = "붙여넣기 되었습니다.";
            MessageBox.Show("붙여넣기 되었습니다.");
        }

        private void ToolStripCut_Click(object sender, EventArgs e)
        {
            //lbResult.Text = "잘라내기 되었습니다.";
            MessageBox.Show("잘라내기 되었습니다.");
        }

        private void toolStripMenu_Font_Click(object sender, EventArgs e)
        {
            FontDialog dlg = new FontDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                button1.Font = dlg.Font;
            }
        }

        private void toolStripMenu_Front_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                button1.ForeColor = dlg.Color;
            }
        }

        private void toolStripMenu_Back_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            if(dlg.ShowDialog() == DialogResult.OK)
            {
                button1.BackColor=dlg.Color;
            }
        }
    }
}
