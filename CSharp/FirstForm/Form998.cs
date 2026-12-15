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
    public partial class Form998 : Form
    {
        public Form998()
        {
            InitializeComponent();
        }
        StringBuilder sb = new StringBuilder();
        int sum = 0;

        private bool RB_Checked = false;
        public void Order_Checked()
        {
            if (CKB_Soon.Checked)
            {
                sb.AppendLine("메인은 " + CKB_Soon.Text);
                sum += int.Parse(Price_Soon.Text);
            }
            if (CKB_Steak.Checked)
            {
                sb.AppendLine("메인은 " + CKB_Steak.Text);
                sum += int.Parse(Price_Steak.Text);
            }
            if (CKB_Pat.Checked)
            {
                sb.AppendLine("메인은 " + CKB_Pat.Text);
                sum += int.Parse(Price_Pat.Text);
            }
            if (CKB_Pasta.Checked)
            {
                sb.AppendLine("메인은 " + CKB_Pasta.Text);
                sum += int.Parse(Price_Pasta.Text);
            }
            if (CKB_Tang.Checked)
            {
                sb.AppendLine("메인은 " + CKB_Tang.Text);
                sum += int.Parse(Price_Tang.Text);
            }
            if (CKB_Rice.Checked)
            {
                sb.AppendLine("메인은 " + CKB_Rice.Text);
                sum += int.Parse(Price_Rice.Text);
            }
            if (RB_Ame.Checked)
            {
                sb.AppendLine("음료는 " + RB_Ame.Text);
                sum += int.Parse(Price_Ame.Text);
            }
            if (RB_Wm.Checked)
            {
                sb.AppendLine("음료는 " + RB_Wm.Text);
                sum += int.Parse(Price_Wm.Text);
            }
            if (RB_Caffe.Checked)
            {
                sb.AppendLine("음료는 " + RB_Caffe.Text);
                sum += int.Parse(Price_Caffe.Text);
            }
            if (RB_Water.Checked)
            {
                sb.AppendLine("음료는 " + RB_Water.Text);
                sum += int.Parse(Price_Water.Text);
            }
        }

        private void BTN_Order_Click(object sender, EventArgs e)
        {
                sb.Clear();
                sum = 0;
                Order_Checked();
                Menu_Result.Text = sb.ToString() + "\n확인 되었습니다.";
                Price_Result.Text = sum.ToString();
        }

        private void BTN_Cancel_Click(object sender, EventArgs e)
        {
            CKB_Pasta.Checked = false;
            CKB_Pat.Checked = false;
            CKB_Rice.Checked = false;
            CKB_Soon.Checked = false;
            CKB_Tang.Checked = false;
            CKB_Steak.Checked = false;
            RB_Ame.Checked = false;
            RB_Caffe.Checked = false;
            RB_Water.Checked = false;
            RB_Wm.Checked = false;
            sb.Clear();
            sum = 0;
            Menu_Result.Text = "";
            Price_Result.Text = "";

            MessageBox.Show("주문을 취소합니다.");
        }
        private bool Event_Checked = false;
        private bool User_Checked = false;

        private void BTN_Event_Click(object sender, EventArgs e)
        {
            if (Event_Agree.Checked)
            {
                MessageBox.Show("이벤트 응모에 개인정보 동의하셨습니다.");
                Event_Checked = true;
            }
            else if (Event_DisAgree.Checked)
            {
                MessageBox.Show("이벤트 응모에 개인정보 동의하지 않으셨습니다.");
                Event_Checked = true;
            }
            else
                MessageBox.Show("이벤트 응모 동의 여부를 선택해주십시요.");
        }
        private void BTN_User_Click(object sender, EventArgs e)
        {
            if (User_Agree.Checked)
            {
                MessageBox.Show("회원 가입에 동의하셨습니다.");
                User_Checked = true;
            }
            else if (User_DisAgree.Checked)
            {
                MessageBox.Show("회원 가입에 동의하지 않으셨습니다.");
                User_Checked = true;
            }
            else
                MessageBox.Show("회원 가입 동의 여부를 선택해주십시요.");
        }

        private void BTN_Req_Click(object sender, EventArgs e)
        {
            MessageBox.Show(richTextBox1.Text + "\n라고 요청하셨습니다.");
        }

        private void CB_Pay_SelectedIndexChanged(object sender, EventArgs e)
        {
            LB_Pay.Items.Clear();
            if (CB_Pay.SelectedIndex == 0)
            {
                LB_Pay.Items.Add("일시불");
                LB_Pay.Items.Add("3개월 할부");
                LB_Pay.Items.Add("6개월 할부");
            }
            else if (CB_Pay.SelectedIndex == 1)
            {
                LB_Pay.Items.Add("K은행");
                LB_Pay.Items.Add("N은행");
                LB_Pay.Items.Add("S은행");
            }
            else if (CB_Pay.SelectedIndex == 2)
            {
                LB_Pay.Items.Add("N포인트");
                LB_Pay.Items.Add("해피포인트");
                LB_Pay.Items.Add("주유포인트");
            }
        }

        private void BTN_Pay_Click(object sender, EventArgs e)
        {
            if (Event_Checked && User_Checked)
            {
                if (CB_Pay.Text == "" || LB_Pay.Text == "")
                {
                    MessageBox.Show("결제 방법 및 정보를 다시 확인해주세요.");
                    return;
                }
                else
                    MessageBox.Show(CB_Pay.Text + " " + LB_Pay.Text + "(으)로\n" + Price_Result.Text + "원 결제가 완료되었습니다.");
            }
            else
                MessageBox.Show("이벤트 응모 및 회원가입 동의 여부를 확인해주세요.");
        }
    }
}
