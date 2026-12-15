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
    public partial class Test4 : Form
    {
        public Test4()
        {
            InitializeComponent();
        }

        private void ToolStripNew_Click(object sender, EventArgs e)
        {
            lbResult.Text = "새 파일을 만들었습니다.";
        }

        private void ToolStripOpen_Click(object sender, EventArgs e)
        {
            lbResult.Text = "파일을 열었습니다.";
        }

        private void ToolStripSave_Click(object sender, EventArgs e)
        {
            lbResult.Text = "저장 되었습니다.";
        }

        private void ToolStripExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ToolStripCopy_Click(object sender, EventArgs e)
        {
            lbResult.Text = "복사 되었습니다.";
        }

        private void ToolStripPaste_Click(object sender, EventArgs e)
        {
            lbResult.Text = "붙여넣기 되었습니다.";
        }

        private void ToolStripCut_Click(object sender, EventArgs e)
        {
            lbResult.Text = "잘라내기 되었습니다.";
        }
    }
}
