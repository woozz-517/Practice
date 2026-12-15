using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;   // 프로세스 사용 유징문

namespace FirstForm
{
    public partial class Form029 : Form
    {
        public Form029()
        {
            InitializeComponent();
        }

        private void ToolStripNew_Click(object sender, EventArgs e)
        {
            //lbResult.Text = "새 파일을 만듭니다.";
            //Form newForm = new Form();
            //newForm.Text = "새로 만들기 폼";
            //newForm.Size = new System.Drawing.Size(500, 500);
            //newForm.Show();

            ////this.Controls.Add(textBox1);
            //textBox1.Text = "";

            // 파일을 저장할 폴더 경로(고정경로: C:\Temp)
            string folderPath = @"C:\Temp";
            // 생성할 파일 이름
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string fileName = $"NewFile_{timestamp}.txt";
            // 전체 파일 경로를 생성(예: C\Temp\NewFile.txt)
            string filePath = Path.Combine(folderPath, fileName);

            try
            {
                // 폴더가 존재하지 않을 경우 폴더 생성
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                if (!File.Exists(filePath))
                {
                    File.Create(filePath).Close();
                    MessageBox.Show($"파일이 생성되었습니다:\n{filePath}", "성공");
                }
                else
                {
                    // 동일한 이름의 파일이 이미 존재하는 경우
                    MessageBox.Show("파일이 이미 존재합니다.", "알림");
                }
            }
            catch (Exception ex)
            {
                // 파일 또는 디렉토리 작업중 오류 발생 시 사용자에게 예외 메시지 표시
                MessageBox.Show("오류 발생: " + ex.Message, "에러");
            }
        }

        private void ToolStripOpen_Click(object sender, EventArgs e)
        {
            lbResult.Text = "파일을 엽니다";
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
            // 계산기 실행 파일 호출
            Process.Start("calc.exe");
        }

        private void toolStripMenuPi_Click(object sender, EventArgs e)
        {
            // 그림판 실행 파일 호출
            Process.Start("mspaint.exe");
        }

        private void toolStripMenuNote_Click(object sender, EventArgs e)
        {
            // 메모장 실행 파일 호출
            Process.Start("notepad.exe");
        }
    }
}
