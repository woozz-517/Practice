namespace FirstForm
{
    partial class Modal2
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            btn_sum = new Button();
            btn_sub = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(92, 88);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 0;
            label1.Text = "피연산자1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(92, 195);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 0;
            label2.Text = "피연산자2";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(185, 85);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(182, 23);
            textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(185, 187);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(182, 23);
            textBox2.TabIndex = 1;
            // 
            // btn_sum
            // 
            btn_sum.Location = new Point(427, 76);
            btn_sum.Name = "btn_sum";
            btn_sum.Size = new Size(107, 39);
            btn_sum.TabIndex = 2;
            btn_sum.Text = "덧셈";
            btn_sum.UseVisualStyleBackColor = true;
            btn_sum.Click += btn_sum_Click;
            // 
            // btn_sub
            // 
            btn_sub.Location = new Point(427, 178);
            btn_sub.Name = "btn_sub";
            btn_sub.Size = new Size(107, 39);
            btn_sub.TabIndex = 2;
            btn_sub.Text = "뺄셈";
            btn_sub.UseVisualStyleBackColor = true;
            btn_sub.Click += btn_sub_Click;
            // 
            // Modal2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(614, 361);
            Controls.Add(btn_sub);
            Controls.Add(btn_sum);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Modal2";
            Text = "Modal2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button btn_sum;
        private Button btn_sub;
    }
}