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
    public partial class ModalForm : Form
    {
        public ModalForm()
        {
            InitializeComponent();
        }

        private void open_toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ModalForm modal = new ModalForm();

            DialogResult result = modal.ShowDialog();

            if (result == DialogResult.OK)
            {
                MessageBox.Show("OK버튼이 눌러졌습니다.");
            }
            else if (result == DialogResult.Yes)
            {
                MessageBox.Show("Yes버튼이 눌러졌습니다.");
            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("No버튼이 눌러졌습니다.");
            }

            modal.Dispose();    // 모달 대화상자의 리소스 해제
            // 모달 대화상자 생성
            //modal.ShowDialog(); // 모달 대화상자가 Close()될 때까지 홀딩 상태

            //modal.Close(); // 모달 대화상자의 리소스 해제
        }

        private void close_toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void modal_data_Click(object sender, EventArgs e)
        {
            ModalDataForm modalData = new ModalDataForm();
            modalData.ShowDialog();

            label1.Text = "연산 결과는 " + modalData.sum + " 입니다.";
        }
    }
}
