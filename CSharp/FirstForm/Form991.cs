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
    public partial class Form991 : Form
    {
        public Form991()
        {
            InitializeComponent();
        }

        private void ToolStripNew_Click(object sender, EventArgs e)
        {
            lbResult.Text = "새 파일을 만듭니다.";

            //Form newForm = new Form();
            //newForm.Text = "새로운 폼 만들기";
            //newForm.Size = new System.Drawing.Size(500, 500);
            //newForm.Show();

            //this.Controls.Add(textBox1);

            //textBox1.Clear();

            string folderPath = @"C:\Temp";
            string fileName = "NewFile.txt";
            string filePath = Path.Combine(folderPath, fileName);

            try
            {
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                if (!File.Exists(filePath))
                {
                    File.Create(filePath).Close();
                    MessageBox.Show($"파일이 생성되었습니다:\n{filePath}", "성공");
                }
                else
                {
                    MessageBox.Show("파일이 이미 존재합니다.", "알림");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("오류 발생" + ex.Message, "에러");
            }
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
            Process.Start("Notepad.exe");
        }

        private void ToolStripCopy_Click(object sender, EventArgs e)
        {
            lbResult2.Text = "복사 되었습니다";
            MessageBox.Show("복사 되었습니다");
        }

        private void ToolStripPaste_Click(object sender, EventArgs e)
        {
            lbResult2.Text = "붙여넣기 되었습니다";
            MessageBox.Show("붙여넣기 되었습니다");
        }

        private void ToolStripCut_Click(object sender, EventArgs e)
        {
            lbResult2.Text = "잘라내기 되었습니다";
            MessageBox.Show("잘라내기 되었습니다");
        }

        private void toolStripMenu_Font_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            if (fontDialog.ShowDialog() == DialogResult.OK)
                btnResult.Font = fontDialog.Font;
        }

        private void toolStripMenu_Front_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if(colorDialog.ShowDialog() == DialogResult.OK)
                btnResult.ForeColor = colorDialog.Color;
        }

        private void toolStripMenu_Back_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
                btnResult.BackColor = colorDialog.Color;
        }
    }
}
