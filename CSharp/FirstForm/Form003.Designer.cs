namespace FirstForm
{
    partial class Form003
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
            Label = new Label();
            la = new Label();
            label3 = new Label();
            label4 = new Label();
            lb_short = new Label();
            lb_int = new Label();
            lb_double = new Label();
            lb_Exception = new Label();
            txt_Number = new System.Windows.Forms.TextBox();
            Btn_short = new Button();
            Btn_int = new Button();
            Btn_double = new Button();
            Btn_All = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(129, 38);
            label1.Name = "label1";
            label1.Size = new Size(311, 37);
            label1.TabIndex = 0;
            label1.Text = "WinForm_DataType Test";
            // 
            // Label
            // 
            Label.AutoSize = true;
            Label.Font = new Font("맑은 고딕", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            Label.Location = new Point(57, 107);
            Label.Name = "Label";
            Label.Size = new Size(56, 25);
            Label.TabIndex = 1;
            Label.Text = "short";
            // 
            // la
            // 
            la.AutoSize = true;
            la.Font = new Font("맑은 고딕", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            la.Location = new Point(57, 164);
            la.Name = "la";
            la.Size = new Size(35, 25);
            la.TabIndex = 1;
            la.Text = "int";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("맑은 고딕", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(57, 224);
            label3.Name = "label3";
            label3.Size = new Size(71, 25);
            label3.TabIndex = 1;
            label3.Text = "double";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("맑은 고딕", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(57, 282);
            label4.Name = "label4";
            label4.Size = new Size(95, 25);
            label4.TabIndex = 1;
            label4.Text = "Exception";
            // 
            // lb_short
            // 
            lb_short.AutoSize = true;
            lb_short.Font = new Font("맑은 고딕", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lb_short.Location = new Point(184, 115);
            lb_short.Name = "lb_short";
            lb_short.Size = new Size(13, 17);
            lb_short.TabIndex = 2;
            lb_short.Text = "-";
            // 
            // lb_int
            // 
            lb_int.AutoSize = true;
            lb_int.Font = new Font("맑은 고딕", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lb_int.Location = new Point(184, 172);
            lb_int.Name = "lb_int";
            lb_int.Size = new Size(13, 17);
            lb_int.TabIndex = 2;
            lb_int.Text = "-";
            // 
            // lb_double
            // 
            lb_double.AutoSize = true;
            lb_double.Font = new Font("맑은 고딕", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lb_double.Location = new Point(184, 232);
            lb_double.Name = "lb_double";
            lb_double.Size = new Size(13, 17);
            lb_double.TabIndex = 2;
            lb_double.Text = "-";
            // 
            // lb_Exception
            // 
            lb_Exception.AutoSize = true;
            lb_Exception.Font = new Font("맑은 고딕", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lb_Exception.Location = new Point(184, 290);
            lb_Exception.Name = "lb_Exception";
            lb_Exception.Size = new Size(13, 17);
            lb_Exception.TabIndex = 2;
            lb_Exception.Text = "-";
            // 
            // txt_Number
            // 
            txt_Number.Location = new Point(57, 379);
            txt_Number.Name = "txt_Number";
            txt_Number.Size = new Size(334, 23);
            txt_Number.TabIndex = 3;
            // 
            // Btn_short
            // 
            Btn_short.Font = new Font("맑은 고딕", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            Btn_short.Location = new Point(433, 115);
            Btn_short.Name = "Btn_short";
            Btn_short.Size = new Size(97, 25);
            Btn_short.TabIndex = 4;
            Btn_short.Text = "short 변환";
            Btn_short.UseVisualStyleBackColor = true;
            Btn_short.Click += Btn_short_Click;
            // 
            // Btn_int
            // 
            Btn_int.Font = new Font("맑은 고딕", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            Btn_int.Location = new Point(433, 163);
            Btn_int.Name = "Btn_int";
            Btn_int.Size = new Size(97, 25);
            Btn_int.TabIndex = 4;
            Btn_int.Text = "int 변환";
            Btn_int.UseVisualStyleBackColor = true;
            Btn_int.Click += Btn_int_Click;
            // 
            // Btn_double
            // 
            Btn_double.Font = new Font("맑은 고딕", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            Btn_double.Location = new Point(433, 223);
            Btn_double.Name = "Btn_double";
            Btn_double.Size = new Size(97, 25);
            Btn_double.TabIndex = 4;
            Btn_double.Text = "double 변환";
            Btn_double.UseVisualStyleBackColor = true;
            Btn_double.Click += Btn_double_Click;
            // 
            // Btn_All
            // 
            Btn_All.Font = new Font("맑은 고딕", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            Btn_All.Location = new Point(433, 377);
            Btn_All.Name = "Btn_All";
            Btn_All.Size = new Size(97, 25);
            Btn_All.TabIndex = 4;
            Btn_All.Text = "전체변환";
            Btn_All.UseVisualStyleBackColor = true;
            Btn_All.Click += Btn_All_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("맑은 고딕", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(57, 414);
            label2.Name = "label2";
            label2.Size = new Size(109, 17);
            label2.TabIndex = 5;
            label2.Text = "* TextBox 컨트롤";
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(569, 450);
            Controls.Add(label2);
            Controls.Add(Btn_All);
            Controls.Add(Btn_double);
            Controls.Add(Btn_int);
            Controls.Add(Btn_short);
            Controls.Add(txt_Number);
            Controls.Add(lb_Exception);
            Controls.Add(lb_double);
            Controls.Add(lb_int);
            Controls.Add(lb_short);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(la);
            Controls.Add(Label);
            Controls.Add(label1);
            Name = "Form3";
            Text = "Form3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label Label;
        private Label la;
        private Label label3;
        private Label label4;
        private Label lb_short;
        private Label lb_int;
        private Label lb_double;
        private Label lb_Exception;
        private System.Windows.Forms.TextBox txt_Number;
        private Button Btn_short;
        private Button Btn_int;
        private Button Btn_double;
        private Button Btn_All;
        private Label label2;
    }
}