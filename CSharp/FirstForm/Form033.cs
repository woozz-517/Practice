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
    public partial class Form033 : Form
    {
        public Form033()
        {
            InitializeComponent();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // 사용자가 선택한 파일의 전체 경로를 가져옴
                //textBox1.Text = openFileDialog1.FileName + " 파일을 엽니다.";

                // StreamReader를 사용해 파일을 읽기모드로 열어줌
                //using (StreamReader sr = new StreamReader(openFileDialog1.FileName))
                //{
                //    textBox1.Text = sr.ReadToEnd();
                //}

                string filePath = openFileDialog1.FileName;
                string str = File.ReadAllText(filePath);
                textBox1.Text = str;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "All File(*.*)|(*.*)";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // using문 사용
                // using 블록을 사용하면 sr(streamWrite 객체)이 사용후 자동으로 닫힘
                // using 블록을 벗어나면 sr.Dispose()가 자동으로 호출되어 파일 리소스가 해제됨
                //using (StreamWriter writer = new StreamWriter(saveFileDialog1.FileName))
                //{
                //    writer.Write(textBox1.Text);
                //    textBox1.Text = saveFileDialog1.FileName + " 파일을 저장합니다.";
                //}

                // 텍스트 박스의 내용을 파일에 저장
                string filePath = saveFileDialog1.FileName;
                File.WriteAllText(filePath, textBox1.Text);
                textBox1.Text = saveFileDialog1.FileName + " 파일을 저정합니다.";
            }
        }

        private void btnFont_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox1.Font = fontDialog1.Font;
            }
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox1.ForeColor = colorDialog1.Color;
            }
        }
    }
}
