namespace FirstForm
{
    partial class Form004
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
            bt_Plus = new Button();
            bt_Minus = new Button();
            bt_Multi = new Button();
            bt_Division = new Button();
            text_Result = new System.Windows.Forms.TextBox();
            text_Num1 = new System.Windows.Forms.TextBox();
            text_Num2 = new System.Windows.Forms.TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // bt_Plus
            // 
            bt_Plus.Font = new Font("Consolas", 26.25F, FontStyle.Regular, GraphicsUnit.Point);
            bt_Plus.Location = new Point(22, 149);
            bt_Plus.Name = "bt_Plus";
            bt_Plus.Size = new Size(79, 54);
            bt_Plus.TabIndex = 0;
            bt_Plus.Text = "+";
            bt_Plus.UseVisualStyleBackColor = true;
            bt_Plus.Click += bt_Plus_Click;
            // 
            // bt_Minus
            // 
            bt_Minus.Font = new Font("Consolas", 26.25F, FontStyle.Regular, GraphicsUnit.Point);
            bt_Minus.Location = new Point(127, 149);
            bt_Minus.Name = "bt_Minus";
            bt_Minus.Size = new Size(79, 54);
            bt_Minus.TabIndex = 0;
            bt_Minus.Text = "-";
            bt_Minus.UseVisualStyleBackColor = true;
            bt_Minus.Click += bt_Minus_Click;
            // 
            // bt_Multi
            // 
            bt_Multi.Font = new Font("Consolas", 26.25F, FontStyle.Regular, GraphicsUnit.Point);
            bt_Multi.Location = new Point(232, 149);
            bt_Multi.Name = "bt_Multi";
            bt_Multi.Size = new Size(79, 54);
            bt_Multi.TabIndex = 0;
            bt_Multi.Text = "*";
            bt_Multi.UseVisualStyleBackColor = true;
            bt_Multi.Click += bt_Multi_Click;
            // 
            // bt_Division
            // 
            bt_Division.Font = new Font("Consolas", 26.25F, FontStyle.Regular, GraphicsUnit.Point);
            bt_Division.Location = new Point(337, 149);
            bt_Division.Name = "bt_Division";
            bt_Division.Size = new Size(79, 54);
            bt_Division.TabIndex = 0;
            bt_Division.Text = "/";
            bt_Division.UseVisualStyleBackColor = true;
            bt_Division.Click += bt_Division_Click;
            // 
            // text_Result
            // 
            text_Result.Location = new Point(82, 31);
            text_Result.Name = "text_Result";
            text_Result.Size = new Size(302, 23);
            text_Result.TabIndex = 1;
            // 
            // text_Num1
            // 
            text_Num1.Location = new Point(82, 92);
            text_Num1.Name = "text_Num1";
            text_Num1.Size = new Size(100, 23);
            text_Num1.TabIndex = 1;
            // 
            // text_Num2
            // 
            text_Num2.Location = new Point(284, 92);
            text_Num2.Name = "text_Num2";
            text_Num2.Size = new Size(100, 23);
            text_Num2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 33);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 2;
            label1.Text = "결과";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 95);
            label2.Name = "label2";
            label2.Size = new Size(26, 15);
            label2.TabIndex = 2;
            label2.Text = "값1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(217, 100);
            label3.Name = "label3";
            label3.Size = new Size(26, 15);
            label3.TabIndex = 2;
            label3.Text = "값2";
            // 
            // button1
            // 
            button1.Font = new Font("맑은 고딕", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            button1.Location = new Point(159, 218);
            button1.Name = "button1";
            button1.Size = new Size(120, 47);
            button1.TabIndex = 3;
            button1.Text = "초기화";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(439, 282);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(text_Num2);
            Controls.Add(text_Num1);
            Controls.Add(text_Result);
            Controls.Add(bt_Division);
            Controls.Add(bt_Multi);
            Controls.Add(bt_Minus);
            Controls.Add(bt_Plus);
            Name = "Form4";
            Text = "Form4";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bt_Plus;
        private Button bt_Minus;
        private Button bt_Multi;
        private Button bt_Division;
        private System.Windows.Forms.TextBox text_Result;
        private System.Windows.Forms.TextBox text_Num1;
        private System.Windows.Forms.TextBox text_Num2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button1;
    }
}