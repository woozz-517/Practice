namespace FirstForm
{
    partial class ModalForm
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
            open_toolStripMenuItem1 = new ToolStripMenuItem();
            modal_data = new ToolStripMenuItem();
            close_toolStripMenuItem2 = new ToolStripMenuItem();
            label1 = new Label();
            btn_Ok = new Button();
            btn_Yes = new Button();
            btn_No = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(614, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { open_toolStripMenuItem1, modal_data, close_toolStripMenuItem2 });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(43, 20);
            toolStripMenuItem1.Text = "파일";
            // 
            // open_toolStripMenuItem1
            // 
            open_toolStripMenuItem1.Name = "open_toolStripMenuItem1";
            open_toolStripMenuItem1.Size = new Size(163, 22);
            open_toolStripMenuItem1.Text = "모달 열기";
            open_toolStripMenuItem1.Click += open_toolStripMenuItem1_Click;
            // 
            // modal_data
            // 
            modal_data.Name = "modal_data";
            modal_data.Size = new Size(163, 22);
            modal_data.Text = "모달-데이터접근";
            modal_data.Click += modal_data_Click;
            // 
            // close_toolStripMenuItem2
            // 
            close_toolStripMenuItem2.Name = "close_toolStripMenuItem2";
            close_toolStripMenuItem2.Size = new Size(163, 22);
            close_toolStripMenuItem2.Text = "닫기";
            close_toolStripMenuItem2.Click += close_toolStripMenuItem2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(12, 411);
            label1.Name = "label1";
            label1.Size = new Size(230, 30);
            label1.TabIndex = 1;
            label1.Text = "모달대화상자 연산결과";
            // 
            // btn_Ok
            // 
            btn_Ok.DialogResult = DialogResult.OK;
            btn_Ok.Location = new Point(220, 44);
            btn_Ok.Name = "btn_Ok";
            btn_Ok.Size = new Size(149, 88);
            btn_Ok.TabIndex = 2;
            btn_Ok.Text = "OK";
            btn_Ok.UseVisualStyleBackColor = true;
            // 
            // btn_Yes
            // 
            btn_Yes.DialogResult = DialogResult.Yes;
            btn_Yes.Location = new Point(220, 153);
            btn_Yes.Name = "btn_Yes";
            btn_Yes.Size = new Size(149, 88);
            btn_Yes.TabIndex = 2;
            btn_Yes.Text = "YES";
            btn_Yes.UseVisualStyleBackColor = true;
            // 
            // btn_No
            // 
            btn_No.DialogResult = DialogResult.No;
            btn_No.Location = new Point(220, 262);
            btn_No.Name = "btn_No";
            btn_No.Size = new Size(149, 88);
            btn_No.TabIndex = 2;
            btn_No.Text = "NO";
            btn_No.UseVisualStyleBackColor = true;
            // 
            // ModalForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(614, 561);
            Controls.Add(btn_No);
            Controls.Add(btn_Yes);
            Controls.Add(btn_Ok);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "ModalForm";
            Text = "ModalForm";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem open_toolStripMenuItem1;
        private ToolStripMenuItem close_toolStripMenuItem2;
        private ToolStripMenuItem modal_data;
        private Label label1;
        private Button btn_Ok;
        private Button btn_Yes;
        private Button btn_No;
    }
}