namespace FirstForm
{
    partial class Test2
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
            label2 = new Label();
            label3 = new Label();
            ckbPencil = new CheckBox();
            ckbSharp = new CheckBox();
            ckbPen = new CheckBox();
            ckbColor = new CheckBox();
            ckbNote = new CheckBox();
            btnEvent = new Button();
            btnCheck = new Button();
            groupBox1 = new GroupBox();
            Radio_no = new RadioButton();
            Radio_yes = new RadioButton();
            lb_order = new Label();
            label4 = new Label();
            tb_menuOut = new TextBox();
            lbPencil = new Label();
            lbSharp = new Label();
            lbPen = new Label();
            lbColor = new Label();
            lbNote = new Label();
            groupBox2 = new GroupBox();
            radioDisagree = new RadioButton();
            radioAgree = new RadioButton();
            btnEnter = new Button();
            label5 = new Label();
            comboBox1 = new ComboBox();
            listBox1 = new ListBox();
            btn_Payment = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(26, 22);
            label1.Name = "label1";
            label1.Size = new Size(214, 21);
            label1.TabIndex = 0;
            label1.Text = "구매하실 상품을 체크하세요";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(26, 185);
            label2.Name = "label2";
            label2.Size = new Size(74, 21);
            label2.TabIndex = 0;
            label2.Text = "주문결과";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(368, 185);
            label3.Name = "label3";
            label3.Size = new Size(199, 21);
            label3.TabIndex = 0;
            label3.Text = "봉투를 구매하시겠습니까?";
            // 
            // ckbPencil
            // 
            ckbPencil.AutoSize = true;
            ckbPencil.Location = new Point(26, 69);
            ckbPencil.Name = "ckbPencil";
            ckbPencil.Size = new Size(50, 19);
            ckbPencil.TabIndex = 1;
            ckbPencil.Text = "연필";
            ckbPencil.UseVisualStyleBackColor = true;
            // 
            // ckbSharp
            // 
            ckbSharp.AutoSize = true;
            ckbSharp.Location = new Point(141, 69);
            ckbSharp.Name = "ckbSharp";
            ckbSharp.Size = new Size(50, 19);
            ckbSharp.TabIndex = 1;
            ckbSharp.Text = "샤프";
            ckbSharp.UseVisualStyleBackColor = true;
            // 
            // ckbPen
            // 
            ckbPen.AutoSize = true;
            ckbPen.Location = new Point(256, 69);
            ckbPen.Name = "ckbPen";
            ckbPen.Size = new Size(50, 19);
            ckbPen.TabIndex = 1;
            ckbPen.Text = "볼펜";
            ckbPen.UseVisualStyleBackColor = true;
            // 
            // ckbColor
            // 
            ckbColor.AutoSize = true;
            ckbColor.Location = new Point(371, 69);
            ckbColor.Name = "ckbColor";
            ckbColor.Size = new Size(62, 19);
            ckbColor.TabIndex = 1;
            ckbColor.Text = "색종이";
            ckbColor.UseVisualStyleBackColor = true;
            // 
            // ckbNote
            // 
            ckbNote.AutoSize = true;
            ckbNote.Location = new Point(498, 69);
            ckbNote.Name = "ckbNote";
            ckbNote.Size = new Size(50, 19);
            ckbNote.TabIndex = 1;
            ckbNote.Text = "노트";
            ckbNote.UseVisualStyleBackColor = true;
            // 
            // btnEvent
            // 
            btnEvent.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnEvent.Location = new Point(26, 120);
            btnEvent.Name = "btnEvent";
            btnEvent.Size = new Size(184, 35);
            btnEvent.TabIndex = 2;
            btnEvent.Text = "주문하기";
            btnEvent.UseVisualStyleBackColor = true;
            btnEvent.Click += btnEvent_Click;
            // 
            // btnCheck
            // 
            btnCheck.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnCheck.Location = new Point(368, 328);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(104, 35);
            btnCheck.TabIndex = 2;
            btnCheck.Text = "확인";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Click += btnCheck_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Radio_no);
            groupBox1.Controls.Add(Radio_yes);
            groupBox1.Location = new Point(368, 227);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(208, 74);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "봉투구매";
            // 
            // Radio_no
            // 
            Radio_no.AutoSize = true;
            Radio_no.Location = new Point(106, 33);
            Radio_no.Name = "Radio_no";
            Radio_no.Size = new Size(61, 19);
            Radio_no.TabIndex = 0;
            Radio_no.TabStop = true;
            Radio_no.Text = "아니오";
            Radio_no.UseVisualStyleBackColor = true;
            // 
            // Radio_yes
            // 
            Radio_yes.AutoSize = true;
            Radio_yes.Location = new Point(16, 33);
            Radio_yes.Name = "Radio_yes";
            Radio_yes.Size = new Size(37, 19);
            Radio_yes.TabIndex = 0;
            Radio_yes.TabStop = true;
            Radio_yes.Text = "예";
            Radio_yes.UseVisualStyleBackColor = true;
            // 
            // lb_order
            // 
            lb_order.AutoSize = true;
            lb_order.Location = new Point(26, 227);
            lb_order.Name = "lb_order";
            lb_order.Size = new Size(12, 15);
            lb_order.TabIndex = 4;
            lb_order.Text = "-";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(26, 394);
            label4.Name = "label4";
            label4.Size = new Size(96, 21);
            label4.TabIndex = 0;
            label4.Text = "포인트 적립";
            // 
            // tb_menuOut
            // 
            tb_menuOut.Location = new Point(173, 187);
            tb_menuOut.Multiline = true;
            tb_menuOut.Name = "tb_menuOut";
            tb_menuOut.Size = new Size(166, 176);
            tb_menuOut.TabIndex = 5;
            // 
            // lbPencil
            // 
            lbPencil.AutoSize = true;
            lbPencil.Location = new Point(82, 69);
            lbPencil.Name = "lbPencil";
            lbPencil.Size = new Size(42, 15);
            lbPencil.TabIndex = 6;
            lbPencil.Text = "13000";
            // 
            // lbSharp
            // 
            lbSharp.AutoSize = true;
            lbSharp.Location = new Point(197, 69);
            lbSharp.Name = "lbSharp";
            lbSharp.Size = new Size(42, 15);
            lbSharp.TabIndex = 6;
            lbSharp.Text = "14000";
            // 
            // lbPen
            // 
            lbPen.AutoSize = true;
            lbPen.Location = new Point(312, 70);
            lbPen.Name = "lbPen";
            lbPen.Size = new Size(42, 15);
            lbPen.TabIndex = 6;
            lbPen.Text = "28000";
            // 
            // lbColor
            // 
            lbColor.AutoSize = true;
            lbColor.Location = new Point(430, 69);
            lbColor.Name = "lbColor";
            lbColor.Size = new Size(42, 15);
            lbColor.TabIndex = 6;
            lbColor.Text = "15000";
            // 
            // lbNote
            // 
            lbNote.AutoSize = true;
            lbNote.Location = new Point(554, 69);
            lbNote.Name = "lbNote";
            lbNote.Size = new Size(42, 15);
            lbNote.TabIndex = 6;
            lbNote.Text = "12000";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(radioDisagree);
            groupBox2.Controls.Add(radioAgree);
            groupBox2.Location = new Point(26, 418);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(280, 56);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "적립하기";
            // 
            // radioDisagree
            // 
            radioDisagree.AutoSize = true;
            radioDisagree.Location = new Point(180, 22);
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
            radioAgree.Location = new Point(28, 22);
            radioAgree.Name = "radioAgree";
            radioAgree.Size = new Size(49, 19);
            radioAgree.TabIndex = 0;
            radioAgree.TabStop = true;
            radioAgree.Text = "동의";
            radioAgree.UseVisualStyleBackColor = true;
            // 
            // btnEnter
            // 
            btnEnter.Location = new Point(182, 392);
            btnEnter.Name = "btnEnter";
            btnEnter.Size = new Size(124, 23);
            btnEnter.TabIndex = 8;
            btnEnter.Text = "적립";
            btnEnter.UseVisualStyleBackColor = true;
            btnEnter.Click += btnEnter_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(26, 517);
            label5.Name = "label5";
            label5.Size = new Size(74, 21);
            label5.TabIndex = 0;
            label5.Text = "결제하기";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "신용카드", "삼성페이", "네이버페이", "카카오페이", "현금" });
            comboBox1.Location = new Point(26, 557);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 9;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(197, 557);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(120, 94);
            listBox1.TabIndex = 10;
            // 
            // btn_Payment
            // 
            btn_Payment.Location = new Point(368, 557);
            btn_Payment.Name = "btn_Payment";
            btn_Payment.Size = new Size(104, 34);
            btn_Payment.TabIndex = 11;
            btn_Payment.Text = "결제하기";
            btn_Payment.UseVisualStyleBackColor = true;
            btn_Payment.Click += btn_Payment_Click;
            // 
            // Test2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(614, 761);
            Controls.Add(btn_Payment);
            Controls.Add(listBox1);
            Controls.Add(comboBox1);
            Controls.Add(btnEnter);
            Controls.Add(groupBox2);
            Controls.Add(lbNote);
            Controls.Add(lbColor);
            Controls.Add(lbPen);
            Controls.Add(lbSharp);
            Controls.Add(lbPencil);
            Controls.Add(tb_menuOut);
            Controls.Add(lb_order);
            Controls.Add(groupBox1);
            Controls.Add(btnCheck);
            Controls.Add(btnEvent);
            Controls.Add(ckbNote);
            Controls.Add(ckbColor);
            Controls.Add(ckbPen);
            Controls.Add(ckbSharp);
            Controls.Add(ckbPencil);
            Controls.Add(label3);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Test2";
            Text = "Test2";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private CheckBox ckbPencil;
        private CheckBox ckbSharp;
        private CheckBox ckbPen;
        private CheckBox ckbColor;
        private CheckBox ckbNote;
        private Button btnEvent;
        private Button btnCheck;
        private GroupBox groupBox1;
        private RadioButton Radio_no;
        private RadioButton Radio_yes;
        private Label lb_order;
        private Label label4;
        private TextBox tb_menuOut;
        private Label lbPencil;
        private Label lbSharp;
        private Label lbPen;
        private Label lbColor;
        private Label lbNote;
        private GroupBox groupBox2;
        private RadioButton radioDisagree;
        private RadioButton radioAgree;
        private Button btnEnter;
        private Label label5;
        private ComboBox comboBox1;
        private ListBox listBox1;
        private Button btn_Payment;
    }
}