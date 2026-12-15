using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FirstForm
{
    public partial class Test2 : Form
    {
        public Test2()
        {
            InitializeComponent();
        }

        StringBuilder sb = new StringBuilder();
        int sum = 0;

        private void btnEvent_Click(object sender, EventArgs e)
        {
            if (ckbPencil.Checked)
            {
                sb.AppendLine(ckbPencil.Text);
                ckbPencil.Checked = false;
                sum += int.Parse(lbPencil.Text);
            }
            if (ckbSharp.Checked)
            {
                sb.AppendLine(ckbSharp.Text);
                ckbSharp.Checked = false;
                sum += int.Parse(lbSharp.Text);
            }
            if (ckbPen.Checked)
            {
                sb.AppendLine(ckbPen.Text);
                ckbPen.Checked = false;
                sum += int.Parse(lbPen.Text);
            }
            if (ckbColor.Checked)
            {
                sb.AppendLine(ckbColor.Text);
                ckbColor.Checked = false;
                sum += int.Parse(lbColor.Text);
            }
            if (ckbNote.Checked)
            {
                sb.AppendLine(ckbNote.Text);
                ckbNote.Checked = false;
                sum += int.Parse(lbNote.Text);
            }
            lb_order.Text = sb.ToString() + "상품을 선택하였습니다";
            tb_menuOut.Text = "주문하신 메뉴의 총금액은 " + sum + "원입니다.";
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (Radio_yes.Checked)
                MessageBox.Show("봉투를 구매합니다");
            else if (Radio_no.Checked)
                MessageBox.Show("봉투를 구매하지 않았습니다");
            else
                MessageBox.Show("봉투 구매에 선택해주세요");

        }

        private bool Point_Enter = false;
        private void btnEnter_Click(object sender, EventArgs e)
        {
            if (radioAgree.Checked)
            {
                MessageBox.Show("적립됩니다.");
                Point_Enter = true;
            }
            else if (radioDisagree.Checked)
            {
                MessageBox.Show("적립되지 않습니다.");
                Point_Enter = true;
            }
            else
                MessageBox.Show("적립여부를 확인해주세요.");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            if (comboBox1.SelectedIndex == 0)
            {
                listBox1.Items.Add("일시불");
                listBox1.Items.Add("2개월할부(무)");
                listBox1.Items.Add("3개월할부(무)");
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                listBox1.Items.Add("삼성카드");
                listBox1.Items.Add("현대카드");
                listBox1.Items.Add("우리카드");
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                listBox1.Items.Add("N포인트");
                listBox1.Items.Add("국민카드");
                listBox1.Items.Add("네이버카드");
            }
            else if (comboBox1.SelectedIndex == 3)
            {
                listBox1.Items.Add("카카오포인트");
                listBox1.Items.Add("카카오카드");
            }
            else if (comboBox1.SelectedIndex == 4)
            {
                listBox1.Items.Add("현금결제");
            }
        }

        private void btn_Payment_Click(object sender, EventArgs e)
        {
            if (Point_Enter == true)
            {
                MessageBox.Show(comboBox1.Text + "(으)로 " +
                listBox1.Text + " 결제방법을 선택하셨습니다.\n" +
                "결제금액은 " + sum + "원 입니다.");
            }
            else if (Point_Enter == false)
            {
                MessageBox.Show("적립여부를 확인해주세요.");
                return;
            }
        }
    }
}
