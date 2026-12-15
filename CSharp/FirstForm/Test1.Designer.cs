namespace FirstForm
{
    partial class Test1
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
            label4 = new Label();
            label5 = new Label();
            lb_Contains = new Label();
            lb_Equals = new Label();
            lb_Length = new Label();
            lb_Tolower = new Label();
            lb_Toupper = new Label();
            btn_contains = new Button();
            btn_init = new Button();
            TextBox = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(37, 38);
            label1.Name = "label1";
            label1.Size = new Size(66, 21);
            label1.TabIndex = 0;
            label1.Text = "Contain";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(37, 93);
            label2.Name = "label2";
            label2.Size = new Size(56, 21);
            label2.TabIndex = 0;
            label2.Text = "Equals";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(37, 148);
            label3.Name = "label3";
            label3.Size = new Size(61, 21);
            label3.TabIndex = 0;
            label3.Text = "Length";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(37, 203);
            label4.Name = "label4";
            label4.Size = new Size(70, 21);
            label4.TabIndex = 0;
            label4.Text = "Tolower";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(37, 258);
            label5.Name = "label5";
            label5.Size = new Size(73, 21);
            label5.TabIndex = 0;
            label5.Text = "Toupper";
            // 
            // lb_Contains
            // 
            lb_Contains.AutoSize = true;
            lb_Contains.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lb_Contains.Location = new Point(137, 38);
            lb_Contains.Name = "lb_Contains";
            lb_Contains.Size = new Size(17, 21);
            lb_Contains.TabIndex = 0;
            lb_Contains.Text = "-";
            // 
            // lb_Equals
            // 
            lb_Equals.AutoSize = true;
            lb_Equals.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lb_Equals.Location = new Point(137, 93);
            lb_Equals.Name = "lb_Equals";
            lb_Equals.Size = new Size(17, 21);
            lb_Equals.TabIndex = 0;
            lb_Equals.Text = "-";
            // 
            // lb_Length
            // 
            lb_Length.AutoSize = true;
            lb_Length.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lb_Length.Location = new Point(137, 148);
            lb_Length.Name = "lb_Length";
            lb_Length.Size = new Size(17, 21);
            lb_Length.TabIndex = 0;
            lb_Length.Text = "-";
            // 
            // lb_Tolower
            // 
            lb_Tolower.AutoSize = true;
            lb_Tolower.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lb_Tolower.Location = new Point(137, 203);
            lb_Tolower.Name = "lb_Tolower";
            lb_Tolower.Size = new Size(17, 21);
            lb_Tolower.TabIndex = 0;
            lb_Tolower.Text = "-";
            // 
            // lb_Toupper
            // 
            lb_Toupper.AutoSize = true;
            lb_Toupper.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lb_Toupper.Location = new Point(137, 258);
            lb_Toupper.Name = "lb_Toupper";
            lb_Toupper.Size = new Size(17, 21);
            lb_Toupper.TabIndex = 0;
            lb_Toupper.Text = "-";
            // 
            // btn_contains
            // 
            btn_contains.Font = new Font("맑은 고딕", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            btn_contains.ForeColor = SystemColors.MenuHighlight;
            btn_contains.Location = new Point(416, 39);
            btn_contains.Name = "btn_contains";
            btn_contains.Size = new Size(126, 40);
            btn_contains.TabIndex = 2;
            btn_contains.Text = "Transform";
            btn_contains.UseVisualStyleBackColor = true;
            btn_contains.Click += btn_contains_Click;
            // 
            // btn_init
            // 
            btn_init.Font = new Font("맑은 고딕", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            btn_init.ForeColor = SystemColors.MenuHighlight;
            btn_init.Location = new Point(416, 105);
            btn_init.Name = "btn_init";
            btn_init.Size = new Size(126, 40);
            btn_init.TabIndex = 2;
            btn_init.Text = "초기화";
            btn_init.UseVisualStyleBackColor = true;
            btn_init.Click += btn_init_Click;
            // 
            // TextBox
            // 
            TextBox.Location = new Point(37, 301);
            TextBox.Multiline = true;
            TextBox.Name = "TextBox";
            TextBox.Size = new Size(505, 94);
            TextBox.TabIndex = 3;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(566, 418);
            Controls.Add(TextBox);
            Controls.Add(btn_init);
            Controls.Add(btn_contains);
            Controls.Add(lb_Toupper);
            Controls.Add(label5);
            Controls.Add(lb_Tolower);
            Controls.Add(label4);
            Controls.Add(lb_Length);
            Controls.Add(lb_Equals);
            Controls.Add(label3);
            Controls.Add(lb_Contains);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form5";
            Text = "Form5";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label lb_Contains;
        private Label lb_Equals;
        private Label lb_Length;
        private Label lb_Tolower;
        private Label lb_Toupper;
        private Button btn_contains;
        private Button btn_init;
        private System.Windows.Forms.TextBox TextBox;
    }
}