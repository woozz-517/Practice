namespace FirstForm
{
    partial class Form014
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
            btnPass = new Button();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(54, 31);
            label1.Name = "label1";
            label1.Size = new Size(131, 15);
            label1.TabIndex = 0;
            label1.Text = "비밀번호를 입력하세요";
            // 
            // btnPass
            // 
            btnPass.Location = new Point(54, 128);
            btnPass.Name = "btnPass";
            btnPass.Size = new Size(75, 23);
            btnPass.TabIndex = 1;
            btnPass.Text = "클릭";
            btnPass.UseVisualStyleBackColor = true;
            btnPass.Click += btnPass_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(54, 84);
            textBox1.MaxLength = 5;
            textBox1.Name = "textBox1";
            textBox1.PasswordChar = '*';
            textBox1.Size = new Size(153, 23);
            textBox1.TabIndex = 2;
            // 
            // Form014
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(261, 195);
            Controls.Add(textBox1);
            Controls.Add(btnPass);
            Controls.Add(label1);
            Name = "Form014";
            Text = "Form014";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnPass;
        private TextBox textBox1;
    }
}