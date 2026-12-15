using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Schema;

namespace FirstForm
{
    public partial class Form012 : Form
    {
        public Form012()
        {
            InitializeComponent();
        }

        string strOrder = "";

        private void btnEvent_Click(object sender, EventArgs e)
        {
            lblOrder.Text = "";

            // checked == true, 체크박스가 체크 되었다면
            if (ckbSoon.Checked == true)
                strOrder += "메인은 " + ckbSoon.Text + "\n";
            if (ckbPasta.Checked == true)
                strOrder += "메인은 " + ckbPasta.Text + "\n";
            if (ckbSteak.Checked == true)
                strOrder += "메인은 " + ckbSteak.Text + "\n";
            if (ckbTang.Checked == true)
                strOrder += "메인은 " + ckbTang.Text + "\n";
            if (ckbNudle.Checked == true)
                strOrder += "메인은 " + ckbNudle.Text + "\n";
            if (ckbRice.Checked == true)
                strOrder += "메인은 " + ckbRice.Text + "\n";

            lblOrder.Text = strOrder + "메뉴를 요청하였습니다.";
            MessageBox.Show("이벤트 응모여부와 회원가입 동의여부를 선택해주세요");
        }

        private bool btnEnterclick = false;
        private void btnEnter_Click_1(object sender, EventArgs e)
        {
            // 라디오버튼은 그룹 중 하나만 선택 가능
            if (radioAgree.Checked == true)
            {
                MessageBox.Show("개인정보에 동의하셨습니다.");
                btnEnterclick = true;
            }
            else if (radioDisagree.Checked)
            {
                MessageBox.Show("개인정보에 동의하지 않으셨습니다.");
                btnEnterclick = true;
            }
            else
                MessageBox.Show("이벤트 응모 선택을 해주세요.");
        }

        private bool btnEnter1click = false;
        private void btnEnter1_Click(object sender, EventArgs e)
        {
            if (radioAgree1.Checked == true)
            {
                MessageBox.Show("회원가입에 동의하셨습니다.");
                btnEnter1click = true;
            }
            else if (radioDisagree1.Checked)
            {
                MessageBox.Show("회원가입에 동의하지 않으셨습니다.");
                btnEnter1click = true;
            }
            else
                MessageBox.Show("회원가입에 동의여부를 확인해주세요.");
        }

        private void btnReceipt_Click(object sender, EventArgs e)
        {
            string strText = textBox1.Text + "\n라고 요구사항이 접수되었습니다.";
            MessageBox.Show(strText);
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (btnEnterclick && btnEnter1click)
            {
                if (cbPay.Text == "" || lbPayInfo.Text == "")
                {
                    MessageBox.Show("결재방법 및 정보를 다시 확인해주세요");
                    return;

                    //Exception ex = new Exception("Payment Error"); 
                    //throw ex;를 입력해서 예외발생이 발생하면 출력되게 함
                }
                else
                {
                    string str = cbPay.Text + "(으)로 " + lbPayInfo.Text + " 결재방법을" +
                        "\n선택하셨습니다." + "\n결제 금액은" + textBox2.Text + "원 입니다.";
                    MessageBox.Show(str);
                }
            }
            else
                MessageBox.Show("이벤트 응모 선택과 회원가입에 동의여부를 확인해주세요.");
        }

        private void cbPay_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 리스트 박스의 값을 지워 초기화한다.
            // 결재수단을 변경하면 리스트 박스의 이전 값이 남아있기 때문
            lbPayInfo.Items.Clear();

            // 콤보박스의 인덱스에 맞춰 리스트 박스의 Item을 재선언한다.
            // 0번째 인덱스, 1번째 인덱스, 2번째 인덱스
            if (cbPay.SelectedIndex == 0)
            {
                lbPayInfo.Items.Add("일시불");
                lbPayInfo.Items.Add("3개월 할부");
                lbPayInfo.Items.Add("6개월 할부");
            }
            else if (cbPay.SelectedIndex == 1)
            {
                lbPayInfo.Items.Add("K은행");
                lbPayInfo.Items.Add("N은행");
                lbPayInfo.Items.Add("S은행");
            }
            else if (cbPay.SelectedIndex == 2)
            {
                lbPayInfo.Items.Add("N포인트");
                lbPayInfo.Items.Add("해피포인트");
                lbPayInfo.Items.Add("주유포인트");
            }
        }
        // 주문 금액의 합을 저장하기 위한 필드 선언 및 초기화
        public int totalPrice = 0;

        // Checked 프로퍼티의 값이 변결될 때마다 CheckedChanger 이벤트 발생
        private void button1_Click(object sender, EventArgs e)
        {
            textBox2.Text = totalPrice.ToString();

            if (RB1.Checked)
                strOrder += "음료는 " + RB1.Text + "\n";
            else if (RB2.Checked)
                strOrder += "음료는 " + RB2.Text + "\n";
            else if (RB3.Checked)
                strOrder += "음료는 " + RB3.Text + "\n";
            else if (RB4.Checked)
                strOrder += "음료는 " + RB4.Text + "\n";
            else
                MessageBox.Show("음료를 선택해주세요");
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            lblOrder.Text = "";
            strOrder = "";
            ckbSoon.Checked = false;
            ckbPasta.Checked = false;
            ckbRice.Checked = false;
            ckbNudle.Checked = false;
            ckbSteak.Checked = false;
            ckbTang.Checked = false;
            RB1.Checked = false;
            RB2.Checked = false;
            RB3.Checked = false;
            RB4.Checked = false;
        }

        private void ckbSoon_CheckedChanged(object sender, EventArgs e)
        {
            int soon = int.Parse(lbSoon.Text);
            if (ckbSoon.Checked)
                totalPrice += soon;
            else
                totalPrice -= soon;
        }

        private void ckbPasta_CheckedChanged(object sender, EventArgs e)
        {
            int pasta = int.Parse(lbPasta.Text);
            if (ckbPasta.Checked)
                totalPrice += pasta;
            else
                totalPrice -= pasta;
        }

        private void ckbSteak_CheckedChanged(object sender, EventArgs e)
        {
            int steak = int.Parse(lbSteak.Text);
            if (ckbSteak.Checked)
                totalPrice += steak;
            else
                totalPrice -= steak;
        }

        private void ckbTang_CheckedChanged(object sender, EventArgs e)
        {
            int tang = int.Parse(lbTang.Text);
            if (ckbTang.Checked)
                totalPrice += tang;
            else
                totalPrice -= tang;
        }

        private void ckbNudle_CheckedChanged(object sender, EventArgs e)
        {
            int nudle = int.Parse(lbNudle.Text);
            if (ckbNudle.Checked)
                totalPrice += nudle;
            else
                totalPrice -= nudle;
        }

        private void ckbRice_CheckedChanged(object sender, EventArgs e)
        {
            int rice = int.Parse(lbRice.Text);
            if (ckbRice.Checked)
                totalPrice += rice;
            else
                totalPrice -= rice;
        }

        private void RB1_CheckedChanged(object sender, EventArgs e)
        {
            int coke = int.Parse(Coke.Text);
            if (RB1.Checked)
                totalPrice += coke;
            else
                totalPrice -= coke;
        }

        private void RB2_CheckedChanged(object sender, EventArgs e)
        {
            int zerocoke = int.Parse(ZeroCoke.Text);
            if (RB2.Checked)
                totalPrice += zerocoke;
            else
                totalPrice -= zerocoke;
        }

        private void RB3_CheckedChanged(object sender, EventArgs e)
        {
            int cider = int.Parse(Cider.Text);
            if (RB3.Checked)
                totalPrice += cider;
            else
                totalPrice -= cider;
        }

        private void RB4_CheckedChanged(object sender, EventArgs e)
        {
            int noselect = int.Parse(NoSelect.Text);
            if (RB4.Checked)
                totalPrice += noselect;
            else
                totalPrice -= noselect;
        }
    }
}
