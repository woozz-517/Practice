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
    public partial class Form018 : Form
    {
        public Form018()
        {
            InitializeComponent();

            // 처음 생성된 컴포넌트를 리스트에 추가
            domainUpDownList.Add(domainUpDown2);
            numericUpDownList.Add(numericUpDown1);

            // 초기 위치 저장
            dx = domainUpDown2.Location.X;
            dy = domainUpDown2.Location.Y;
            nx = numericUpDown1.Location.X;
            ny = numericUpDown1.Location.Y;
        }

        List<DomainUpDown> domainUpDownList = new List<DomainUpDown>();

        List<NumericUpDown> numericUpDownList = new List<NumericUpDown>();

        int y = 30;
        int cnt = 1;
        int dx, dy;
        int nx, ny;

        static int[] price = new int[] { 7000, 9000, 9000, 11000, 10000, 15000 };
        static string[] menu = new string[] { "짜장면", "짬뽕", "간짜장", "쟁반짜장", "해물짬뽕", "꿔바로우" };


        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 새로운 DomainUpDown과 NumericUpDown 생성
            DomainUpDown domainUpDown = new DomainUpDown();
            NumericUpDown numericUpDown = new NumericUpDown();

            for (int i = 0; i < domainUpDown2.Items.Count; i++)
            {
                domainUpDown.Items.Add(domainUpDown2.Items[i]);
            }

            //domainUpDown.Location = new System.Drawing.Point(131, 20 + y);
            //numericUpDown.Location = new System.Drawing.Point(314, 20 + y);

            // 새 컴포넌트 위치 설정
            domainUpDown.Location = new Point(dx, dy + y);
            numericUpDown.Location = new Point(nx, ny + y);
            // 다음 위치를 위해 Y좌표 증가
            y += 30;

            domainUpDownList.Add(domainUpDown);
            numericUpDownList.Add(numericUpDown);
            cnt++;

            for (int i = 0; i < domainUpDownList.Count; i++)
            {
                Controls.Add(domainUpDownList[i]);
                Controls.Add(numericUpDownList[i]);
            }
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (cnt != 1)
            {
                // 마지막으로 추가된 컨트롤 제거
                Controls.Remove(domainUpDownList[cnt - 1]);
                Controls.Remove(numericUpDownList[cnt - 1]);
                // 리스트에서도 제거
                domainUpDownList.RemoveAt(cnt - 1);
                numericUpDownList.RemoveAt(cnt - 1);
                y -= 30;
                cnt--;
            }
            else
            {
                MessageBox.Show("더이상 못지움");
                cnt = 1;
            }
        }

        private void btn_result_Click(object sender, EventArgs e)
        {
            int sum = 0;        // 총합
            int num = 0;        // 현재 선택 항목의 금액

            // 모든 항목에 대해
            for (int i = 0; i < cnt; i++)
            {
                for (int k = 0; k < menu.Length; k++)
                {
                    // 선택된 메뉴와 일치하는 항목이 있다면
                    if (domainUpDownList[i].Text == menu[k])
                    {
                        // 선택된 수량 * 해당 메뉴 가격
                        // 오류 : numericUpDown1.Value를 사용하면 안되고,
                        // 각 항목의 뉴머릭 사용
                        num = price[k] * (int)numericUpDownList[i].Value;
                        sum += num;
                    }
                }
            }
            // 결과 출력
            lb_result_price.Text = sum.ToString();
        }
    }
}
