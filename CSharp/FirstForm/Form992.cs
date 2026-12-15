using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FirstForm
{
    public partial class Form992 : Form
    {
        public Form992()
        {
            InitializeComponent();
        }

        private void ToolStripNew_Click(object sender, EventArgs e)
        {
            lbResult.Text = "새 파일을 만듭니다.";

            Form newform = new Form();
            newform.Text = "새로 만들기 폼";
            newform.Size = new Size(500, 500);
            newform.Show();

            textBox1.Clear();
            TextBox textbox2 = new TextBox();
            textbox2.Multiline = true;
            textbox2.Dock = DockStyle.Fill;
            newform.Controls.Add(textbox2);
        }

        private void ToolStripOpen_Click(object sender, EventArgs e)
        {
            lbResult.Text = "파일을 엽니다.";
        }

        private void ToolStripSave_Click(object sender, EventArgs e)
        {
            lbResult.Text = "파일을 저장합니다.";
        }

        private void ToolStripExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }



        private void toolStripMenuCa_Click(object sender, EventArgs e)
        {
            Process.Start("calc.exe");
        }

        private void toolStripMenuPi_Click(object sender, EventArgs e)
        {
            Process.Start("mspaint.exe");
        }

        private void toolStripMenuNote_Click(object sender, EventArgs e)
        {
            Process.Start("notepad.exe");
        }

        private void ToolStripCopy_Click(object sender, EventArgs e)
        {
            MessageBox.Show("복사 되었습니다.");
        }

        private void ToolStripPaste_Click(object sender, EventArgs e)
        {
            MessageBox.Show("붙여넣기 되었습니다.");
        }

        private void ToolStripCut_Click(object sender, EventArgs e)
        {
            MessageBox.Show("잘라내기 되었습니다.");
        }

        private void toolStripMenu_Font_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                lbResult.Font = fontDialog.Font;
            }
        }

        private void toolStripMenu_Front_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if(colorDialog.ShowDialog() == DialogResult.OK)
            {
                btn_Result.ForeColor = colorDialog.Color;
            }
        }

        private void toolStripMenu_Back_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                btn_Result.BackColor = colorDialog.Color;
            }
        }
    }
}
