namespace FirstForm
{
    partial class Form012
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            ckbSoon = new CheckBox();
            ckbSteak = new CheckBox();
            ckbPasta = new CheckBox();
            ckbTang = new CheckBox();
            lblOrder = new Label();
            btnEvent = new Button();
            label2 = new Label();
            groupBox1 = new GroupBox();
            btnEnter = new Button();
            radioDisagree = new RadioButton();
            radioAgree = new RadioButton();
            groupBox2 = new GroupBox();
            btnEnter1 = new Button();
            radioDisagree1 = new RadioButton();
            radioAgree1 = new RadioButton();
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            btnReceipt = new Button();
            label5 = new Label();
            label6 = new Label();
            cbPay = new ComboBox();
            lbPayInfo = new ListBox();
            btnPay = new Button();
            ckbNudle = new CheckBox();
            ckbRice = new CheckBox();
            lbSteak = new Label();
            lbSoon = new Label();
            lbNudle = new Label();
            lbTang = new Label();
            lbRice = new Label();
            lbPasta = new Label();
            LblPay = new Label();
            button1 = new Button();
            btnCancel = new Button();
            textBox2 = new TextBox();
            label7 = new Label();
            label8 = new Label();
            groupBox3 = new GroupBox();
            ZeroCoke = new Label();
            NoSelect = new Label();
            Coke = new Label();
            Cider = new Label();
            RB4 = new RadioButton();
            RB3 = new RadioButton();
            RB2 = new RadioButton();
            RB1 = new RadioButton();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(134, 32);
            label1.TabIndex = 0;
            label1.Text = "주문하세요";
            // 
            // ckbSoon
            // 
            ckbSoon.AutoSize = true;
            ckbSoon.Location = new Point(12, 69);
            ckbSoon.Name = "ckbSoon";
            ckbSoon.Size = new Size(62, 19);
            ckbSoon.TabIndex = 1;
            ckbSoon.Text = "순대국";
            ckbSoon.UseVisualStyleBackColor = true;
            ckbSoon.CheckedChanged += ckbSoon_CheckedChanged;
            // 
            // ckbSteak
            // 
            ckbSteak.AutoSize = true;
            ckbSteak.Location = new Point(12, 94);
            ckbSteak.Name = "ckbSteak";
            ckbSteak.Size = new Size(74, 19);
            ckbSteak.TabIndex = 1;
            ckbSteak.Text = "스테이크";
            ckbSteak.UseVisualStyleBackColor = true;
            ckbSteak.CheckedChanged += ckbSteak_CheckedChanged;
            // 
            // ckbPasta
            // 
            ckbPasta.AutoSize = true;
            ckbPasta.Location = new Point(185, 69);
            ckbPasta.Name = "ckbPasta";
            ckbPasta.Size = new Size(62, 19);
            ckbPasta.TabIndex = 1;
            ckbPasta.Text = "파스타";
            ckbPasta.UseVisualStyleBackColor = true;
            ckbPasta.CheckedChanged += ckbPasta_CheckedChanged;
            // 
            // ckbTang
            // 
            ckbTang.AutoSize = true;
            ckbTang.Location = new Point(185, 94);
            ckbTang.Name = "ckbTang";
            ckbTang.Size = new Size(62, 19);
            ckbTang.TabIndex = 1;
            ckbTang.Text = "탕수육";
            ckbTang.UseVisualStyleBackColor = true;
            ckbTang.CheckedChanged += ckbTang_CheckedChanged;
            // 
            // lblOrder
            // 
            lblOrder.AutoSize = true;
            lblOrder.Font = new Font("맑은 고딕", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblOrder.Location = new Point(395, 68);
            lblOrder.Name = "lblOrder";
            lblOrder.Size = new Size(60, 17);
            lblOrder.TabIndex = 2;
            lblOrder.Text = "주문결과";
            // 
            // btnEvent
            // 
            btnEvent.BackColor = Color.WhiteSmoke;
            btnEvent.Font = new Font("맑은 고딕", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            btnEvent.Location = new Point(370, 12);
            btnEvent.Name = "btnEvent";
            btnEvent.Size = new Size(160, 35);
            btnEvent.TabIndex = 3;
            btnEvent.Text = "주문확인";
            btnEvent.UseVisualStyleBackColor = false;
            btnEvent.Click += btnEvent_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(12, 437);
            label2.Name = "label2";
            label2.Size = new Size(352, 21);
            label2.TabIndex = 4;
            label2.Text = "이벤트에 응모하려면 개인정보를 동의해주세요.";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnEnter);
            groupBox1.Controls.Add(radioDisagree);
            groupBox1.Controls.Add(radioAgree);
            groupBox1.Location = new Point(12, 476);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(352, 55);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "개인정보동의";
            // 
            // btnEnter
            // 
            btnEnter.BackColor = Color.WhiteSmoke;
            btnEnter.Location = new Point(253, 20);
            btnEnter.Name = "btnEnter";
            btnEnter.Size = new Size(75, 23);
            btnEnter.TabIndex = 1;
            btnEnter.Text = "응모";
            btnEnter.UseVisualStyleBackColor = false;
            btnEnter.Click += btnEnter_Click_1;
            // 
            // radioDisagree
            // 
            radioDisagree.AutoSize = true;
            radioDisagree.Location = new Point(111, 22);
            radioDisagree.Name = "radioDisagree";
            radioDisagree.Size = new Size(73, 19);
            radioDisagree.TabIndex = 0;
            radioDisagree.TabStop = true;
            radioDisagree.Text = "동의안함";
            radioDisagree.UseVisualStyleBackColor = true;
            // 
            // radioAgree
            // 
            radioAgree.AutoSize = true;
            radioAgree.Location = new Point(30, 22);
            radioAgree.Name = "radioAgree";
            radioAgree.Size = new Size(49, 19);
            radioAgree.TabIndex = 0;
            radioAgree.TabStop = true;
            radioAgree.Text = "동의";
            radioAgree.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnEnter1);
            groupBox2.Controls.Add(radioDisagree1);
            groupBox2.Controls.Add(radioAgree1);
            groupBox2.Location = new Point(12, 587);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(352, 55);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "회원가입";
            // 
            // btnEnter1
            // 
            btnEnter1.BackColor = Color.WhiteSmoke;
            btnEnter1.Location = new Point(253, 20);
            btnEnter1.Name = "btnEnter1";
            btnEnter1.Size = new Size(75, 23);
            btnEnter1.TabIndex = 1;
            btnEnter1.Text = "가입하기";
            btnEnter1.UseVisualStyleBackColor = false;
            btnEnter1.Click += btnEnter1_Click;
            // 
            // radioDisagree1
            // 
            radioDisagree1.AutoSize = true;
            radioDisagree1.Location = new Point(111, 22);
            radioDisagree1.Name = "radioDisagree1";
            radioDisagree1.Size = new Size(73, 19);
            radioDisagree1.TabIndex = 0;
            radioDisagree1.TabStop = true;
            radioDisagree1.Text = "동의안함";
            radioDisagree1.UseVisualStyleBackColor = true;
            // 
            // radioAgree1
            // 
            radioAgree1.AutoSize = true;
            radioAgree1.Location = new Point(30, 22);
            radioAgree1.Name = "radioAgree1";
            radioAgree1.Size = new Size(49, 19);
            radioAgree1.TabIndex = 0;
            radioAgree1.TabStop = true;
            radioAgree1.Text = "동의";
            radioAgree1.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(12, 549);
            label3.Name = "label3";
            label3.Size = new Size(300, 21);
            label3.TabIndex = 4;
            label3.Text = "회원가입을 원하시면 동의를 눌러주세요";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(12, 684);
            label4.Name = "label4";
            label4.Size = new Size(134, 21);
            label4.TabIndex = 4;
            label4.Text = "주문 시 요구사항";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 708);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(226, 72);
            textBox1.TabIndex = 6;
            // 
            // btnReceipt
            // 
            btnReceipt.BackColor = Color.WhiteSmoke;
            btnReceipt.Location = new Point(265, 732);
            btnReceipt.Name = "btnReceipt";
            btnReceipt.Size = new Size(75, 23);
            btnReceipt.TabIndex = 7;
            btnReceipt.Text = "접수";
            btnReceipt.UseVisualStyleBackColor = false;
            btnReceipt.Click += btnReceipt_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(12, 807);
            label5.Name = "label5";
            label5.Size = new Size(74, 21);
            label5.TabIndex = 8;
            label5.Text = "결재방법";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label6.Location = new Point(123, 807);
            label6.Name = "label6";
            label6.Size = new Size(74, 21);
            label6.TabIndex = 8;
            label6.Text = "결재방법";
            // 
            // cbPay
            // 
            cbPay.FormattingEnabled = true;
            cbPay.Items.AddRange(new object[] { "신용카드", "무통장입금", "포인트" });
            cbPay.Location = new Point(12, 840);
            cbPay.Name = "cbPay";
            cbPay.Size = new Size(89, 23);
            cbPay.TabIndex = 9;
            cbPay.SelectedIndexChanged += cbPay_SelectedIndexChanged;
            // 
            // lbPayInfo
            // 
            lbPayInfo.FormattingEnabled = true;
            lbPayInfo.ItemHeight = 15;
            lbPayInfo.Location = new Point(123, 840);
            lbPayInfo.Name = "lbPayInfo";
            lbPayInfo.Size = new Size(115, 94);
            lbPayInfo.TabIndex = 10;
            // 
            // btnPay
            // 
            btnPay.Location = new Point(265, 839);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(75, 23);
            btnPay.TabIndex = 11;
            btnPay.Text = "결재";
            btnPay.UseVisualStyleBackColor = true;
            btnPay.Click += btnPay_Click;
            // 
            // ckbNudle
            // 
            ckbNudle.AutoSize = true;
            ckbNudle.Location = new Point(12, 119);
            ckbNudle.Name = "ckbNudle";
            ckbNudle.Size = new Size(62, 19);
            ckbNudle.TabIndex = 1;
            ckbNudle.Text = "팟타이";
            ckbNudle.UseVisualStyleBackColor = true;
            ckbNudle.CheckedChanged += ckbNudle_CheckedChanged;
            // 
            // ckbRice
            // 
            ckbRice.AutoSize = true;
            ckbRice.Location = new Point(185, 119);
            ckbRice.Name = "ckbRice";
            ckbRice.Size = new Size(62, 19);
            ckbRice.TabIndex = 1;
            ckbRice.Text = "볶음밥";
            ckbRice.UseVisualStyleBackColor = true;
            ckbRice.CheckedChanged += ckbRice_CheckedChanged;
            // 
            // lbSteak
            // 
            lbSteak.AutoSize = true;
            lbSteak.Location = new Point(92, 95);
            lbSteak.Name = "lbSteak";
            lbSteak.Size = new Size(42, 15);
            lbSteak.TabIndex = 12;
            lbSteak.Text = "29000";
            // 
            // lbSoon
            // 
            lbSoon.AutoSize = true;
            lbSoon.Location = new Point(92, 70);
            lbSoon.Name = "lbSoon";
            lbSoon.Size = new Size(35, 15);
            lbSoon.TabIndex = 12;
            lbSoon.Text = "8000";
            // 
            // lbNudle
            // 
            lbNudle.AutoSize = true;
            lbNudle.Location = new Point(92, 120);
            lbNudle.Name = "lbNudle";
            lbNudle.Size = new Size(42, 15);
            lbNudle.TabIndex = 12;
            lbNudle.Text = "11000";
            // 
            // lbTang
            // 
            lbTang.AutoSize = true;
            lbTang.Location = new Point(253, 95);
            lbTang.Name = "lbTang";
            lbTang.Size = new Size(42, 15);
            lbTang.TabIndex = 12;
            lbTang.Text = "25000";
            // 
            // lbRice
            // 
            lbRice.AutoSize = true;
            lbRice.Location = new Point(253, 120);
            lbRice.Name = "lbRice";
            lbRice.Size = new Size(35, 15);
            lbRice.TabIndex = 12;
            lbRice.Text = "9000";
            // 
            // lbPasta
            // 
            lbPasta.AutoSize = true;
            lbPasta.Location = new Point(253, 70);
            lbPasta.Name = "lbPasta";
            lbPasta.Size = new Size(42, 15);
            lbPasta.TabIndex = 12;
            lbPasta.Text = "12000";
            // 
            // LblPay
            // 
            LblPay.AutoSize = true;
            LblPay.Location = new Point(13, 203);
            LblPay.Name = "LblPay";
            LblPay.Size = new Size(67, 15);
            LblPay.TabIndex = 13;
            LblPay.Text = "주문합계액";
            // 
            // button1
            // 
            button1.Location = new Point(12, 162);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 14;
            button1.Text = "주문하기";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(212, 162);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "주문취소";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(86, 200);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(201, 23);
            textBox2.TabIndex = 15;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("맑은 고딕", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label7.Location = new Point(13, 253);
            label7.Name = "label7";
            label7.Size = new Size(134, 32);
            label7.TabIndex = 0;
            label7.Text = "주문하세요";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("맑은 고딕", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label8.Location = new Point(12, 253);
            label8.Name = "label8";
            label8.Size = new Size(142, 32);
            label8.TabIndex = 0;
            label8.Text = "음료수 선택";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(ZeroCoke);
            groupBox3.Controls.Add(NoSelect);
            groupBox3.Controls.Add(Coke);
            groupBox3.Controls.Add(Cider);
            groupBox3.Controls.Add(RB4);
            groupBox3.Controls.Add(RB3);
            groupBox3.Controls.Add(RB2);
            groupBox3.Controls.Add(RB1);
            groupBox3.Location = new Point(13, 288);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(351, 109);
            groupBox3.TabIndex = 16;
            groupBox3.TabStop = false;
            groupBox3.Text = "음료수 종류";
            // 
            // ZeroCoke
            // 
            ZeroCoke.AutoSize = true;
            ZeroCoke.Location = new Point(277, 36);
            ZeroCoke.Name = "ZeroCoke";
            ZeroCoke.Size = new Size(35, 15);
            ZeroCoke.TabIndex = 18;
            ZeroCoke.Text = "3000";
            // 
            // NoSelect
            // 
            NoSelect.AutoSize = true;
            NoSelect.Location = new Point(297, 70);
            NoSelect.Name = "NoSelect";
            NoSelect.Size = new Size(14, 15);
            NoSelect.TabIndex = 18;
            NoSelect.Text = "0";
            // 
            // Coke
            // 
            Coke.AutoSize = true;
            Coke.Location = new Point(79, 36);
            Coke.Name = "Coke";
            Coke.Size = new Size(35, 15);
            Coke.TabIndex = 18;
            Coke.Text = "3000";
            // 
            // Cider
            // 
            Cider.AutoSize = true;
            Cider.Location = new Point(79, 70);
            Cider.Name = "Cider";
            Cider.Size = new Size(35, 15);
            Cider.TabIndex = 18;
            Cider.Text = "2500";
            // 
            // RB4
            // 
            RB4.AutoSize = true;
            RB4.Location = new Point(176, 68);
            RB4.Name = "RB4";
            RB4.Size = new Size(97, 19);
            RB4.TabIndex = 17;
            RB4.TabStop = true;
            RB4.Text = "선택하지않음";
            RB4.UseVisualStyleBackColor = true;
            RB4.CheckedChanged += RB4_CheckedChanged;
            // 
            // RB3
            // 
            RB3.AutoSize = true;
            RB3.Location = new Point(12, 68);
            RB3.Name = "RB3";
            RB3.Size = new Size(61, 19);
            RB3.TabIndex = 17;
            RB3.TabStop = true;
            RB3.Text = "사이다";
            RB3.UseVisualStyleBackColor = true;
            RB3.CheckedChanged += RB3_CheckedChanged;
            // 
            // RB2
            // 
            RB2.AutoSize = true;
            RB2.Location = new Point(176, 34);
            RB2.Name = "RB2";
            RB2.Size = new Size(73, 19);
            RB2.TabIndex = 17;
            RB2.TabStop = true;
            RB2.Text = "제로콜라";
            RB2.UseVisualStyleBackColor = true;
            RB2.CheckedChanged += RB2_CheckedChanged;
            // 
            // RB1
            // 
            RB1.AutoSize = true;
            RB1.Location = new Point(12, 34);
            RB1.Name = "RB1";
            RB1.Size = new Size(49, 19);
            RB1.TabIndex = 17;
            RB1.TabStop = true;
            RB1.Text = "콜라";
            RB1.UseVisualStyleBackColor = true;
            RB1.CheckedChanged += RB1_CheckedChanged;
            // 
            // Form012
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.Silver;
            ClientSize = new Size(584, 561);
            Controls.Add(groupBox3);
            Controls.Add(textBox2);
            Controls.Add(btnCancel);
            Controls.Add(button1);
            Controls.Add(LblPay);
            Controls.Add(lbPasta);
            Controls.Add(lbRice);
            Controls.Add(lbSoon);
            Controls.Add(lbTang);
            Controls.Add(lbNudle);
            Controls.Add(lbSteak);
            Controls.Add(btnPay);
            Controls.Add(lbPayInfo);
            Controls.Add(cbPay);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(btnReceipt);
            Controls.Add(textBox1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnEvent);
            Controls.Add(lblOrder);
            Controls.Add(ckbRice);
            Controls.Add(ckbNudle);
            Controls.Add(ckbTang);
            Controls.Add(ckbSteak);
            Controls.Add(ckbPasta);
            Controls.Add(ckbSoon);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label1);
            Name = "Form012";
            Text = "너만의 키오스크";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private CheckBox ckbSoon;
        private CheckBox ckbSteak;
        private CheckBox ckbPasta;
        private CheckBox ckbTang;
        private Label lblOrder;
        private Button btnEvent;
        private Label label2;
        private GroupBox groupBox1;
        private Button btnEnter;
        private RadioButton radioDisagree;
        private RadioButton radioAgree;
        private GroupBox groupBox2;
        private Button btnEnter1;
        private RadioButton radioDisagree1;
        private RadioButton radioAgree1;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private Button btnReceipt;
        private Label label5;
        private Label label6;
        private ComboBox cbPay;
        private ListBox lbPayInfo;
        private Button btnPay;
        private CheckBox ckbNudle;
        private CheckBox ckbRice;
        private Label lbSteak;
        private Label lbSoon;
        private Label lbNudle;
        private Label lbTang;
        private Label lbRice;
        private Label lbPasta;
        private Label LblPay;
        private Button button1;
        private Button btnCancel;
        private TextBox textBox2;
        private Label label7;
        private Label label8;
        private GroupBox groupBox3;
        private Label ZeroCoke;
        private Label NoSelect;
        private Label Coke;
        private Label Cider;
        private RadioButton RB4;
        private RadioButton RB3;
        private RadioButton RB2;
        private RadioButton RB1;
    }
}