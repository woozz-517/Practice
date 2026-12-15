namespace FirstForm
{
    partial class Form006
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
            richTextBox1 = new RichTextBox();
            bt_For = new Button();
            bt_Foreach = new Button();
            bt_While = new Button();
            bt_DoWhile = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(12, 352);
            label1.Name = "label1";
            label1.Size = new Size(85, 17);
            label1.TabIndex = 0;
            label1.Text = "*RichTextBox";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(12, 12);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(394, 337);
            richTextBox1.TabIndex = 1;
            richTextBox1.Text = "";
            // 
            // bt_For
            // 
            bt_For.Location = new Point(412, 12);
            bt_For.Name = "bt_For";
            bt_For.Size = new Size(150, 60);
            bt_For.TabIndex = 2;
            bt_For.Text = "For문";
            bt_For.UseVisualStyleBackColor = true;
            bt_For.Click += bt_For_Click;
            // 
            // bt_Foreach
            // 
            bt_Foreach.Location = new Point(412, 104);
            bt_Foreach.Name = "bt_Foreach";
            bt_Foreach.Size = new Size(150, 60);
            bt_Foreach.TabIndex = 2;
            bt_Foreach.Text = "Foreach문";
            bt_Foreach.UseVisualStyleBackColor = true;
            bt_Foreach.Click += bt_Foreach_Click;
            // 
            // bt_While
            // 
            bt_While.Location = new Point(412, 196);
            bt_While.Name = "bt_While";
            bt_While.Size = new Size(150, 60);
            bt_While.TabIndex = 2;
            bt_While.Text = "While문";
            bt_While.UseVisualStyleBackColor = true;
            bt_While.Click += bt_While_Click;
            // 
            // bt_DoWhile
            // 
            bt_DoWhile.Location = new Point(412, 288);
            bt_DoWhile.Name = "bt_DoWhile";
            bt_DoWhile.Size = new Size(150, 60);
            bt_DoWhile.TabIndex = 2;
            bt_DoWhile.Text = "doWhile문";
            bt_DoWhile.UseVisualStyleBackColor = true;
            bt_DoWhile.Click += bt_DoWhile_Click;
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(574, 375);
            Controls.Add(bt_DoWhile);
            Controls.Add(bt_While);
            Controls.Add(bt_Foreach);
            Controls.Add(bt_For);
            Controls.Add(richTextBox1);
            Controls.Add(label1);
            Name = "Form6";
            Text = "Form6";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private RichTextBox richTextBox1;
        private Button bt_For;
        private Button bt_Foreach;
        private Button bt_While;
        private Button bt_DoWhile;
    }
}