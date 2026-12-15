namespace FirstForm
{
    partial class Form032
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
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            open_toolStripMenuItem = new ToolStripMenuItem();
            close_toolStripMenuItem = new ToolStripMenuItem();
            btn_Yes = new Button();
            btn_Ok = new Button();
            btn_No = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(612, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { open_toolStripMenuItem, close_toolStripMenuItem });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(53, 24);
            toolStripMenuItem1.Text = "파일";
            // 
            // open_toolStripMenuItem
            // 
            open_toolStripMenuItem.Name = "open_toolStripMenuItem";
            open_toolStripMenuItem.Size = new Size(152, 26);
            open_toolStripMenuItem.Text = "모달열기";
            open_toolStripMenuItem.Click += open_toolStripMenuItem_Click;
            // 
            // close_toolStripMenuItem
            // 
            close_toolStripMenuItem.Name = "close_toolStripMenuItem";
            close_toolStripMenuItem.Size = new Size(152, 26);
            close_toolStripMenuItem.Text = "닫기";
            close_toolStripMenuItem.Click += close_toolStripMenuItem_Click;
            // 
            // btn_Yes
            // 
            btn_Yes.DialogResult = DialogResult.Yes;
            btn_Yes.Location = new Point(222, 164);
            btn_Yes.Name = "btn_Yes";
            btn_Yes.Size = new Size(169, 75);
            btn_Yes.TabIndex = 1;
            btn_Yes.Text = "Yes";
            btn_Yes.UseVisualStyleBackColor = true;
            // 
            // btn_Ok
            // 
            btn_Ok.DialogResult = DialogResult.OK;
            btn_Ok.Location = new Point(222, 50);
            btn_Ok.Name = "btn_Ok";
            btn_Ok.Size = new Size(169, 75);
            btn_Ok.TabIndex = 1;
            btn_Ok.Text = "OK";
            btn_Ok.UseVisualStyleBackColor = true;
            // 
            // btn_No
            // 
            btn_No.DialogResult = DialogResult.No;
            btn_No.Location = new Point(222, 288);
            btn_No.Name = "btn_No";
            btn_No.Size = new Size(169, 75);
            btn_No.TabIndex = 1;
            btn_No.Text = "No";
            btn_No.UseVisualStyleBackColor = true;
            // 
            // Form032
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(612, 403);
            Controls.Add(btn_Ok);
            Controls.Add(btn_No);
            Controls.Add(btn_Yes);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form032";
            Text = "Form032";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem open_toolStripMenuItem;
        private ToolStripMenuItem close_toolStripMenuItem;
        private Button btn_Yes;
        private Button btn_Ok;
        private Button btn_No;
    }
}