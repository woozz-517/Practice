namespace FirstForm
{
    partial class Test4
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
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            contextMenuStrip1 = new ContextMenuStrip(components);
            ToolStripFile = new ToolStripMenuItem();
            ToolStripNew = new ToolStripMenuItem();
            ToolStripOpen = new ToolStripMenuItem();
            ToolStripSave = new ToolStripMenuItem();
            ToolStripExit = new ToolStripMenuItem();
            ToolStripCopy = new ToolStripMenuItem();
            ToolStripPaste = new ToolStripMenuItem();
            ToolStripCut = new ToolStripMenuItem();
            lbResult = new Label();
            menuStrip1.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { ToolStripFile });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(614, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { ToolStripCopy, ToolStripPaste, ToolStripCut });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(181, 92);
            // 
            // ToolStripFile
            // 
            ToolStripFile.DropDownItems.AddRange(new ToolStripItem[] { ToolStripNew, ToolStripOpen, ToolStripSave, ToolStripExit });
            ToolStripFile.Name = "ToolStripFile";
            ToolStripFile.Size = new Size(43, 20);
            ToolStripFile.Text = "파일";
            // 
            // ToolStripNew
            // 
            ToolStripNew.Name = "ToolStripNew";
            ToolStripNew.Size = new Size(180, 22);
            ToolStripNew.Text = "새로만들기";
            ToolStripNew.Click += ToolStripNew_Click;
            // 
            // ToolStripOpen
            // 
            ToolStripOpen.Name = "ToolStripOpen";
            ToolStripOpen.ShortcutKeys = Keys.Control | Keys.O;
            ToolStripOpen.Size = new Size(180, 22);
            ToolStripOpen.Text = "열기";
            ToolStripOpen.Click += ToolStripOpen_Click;
            // 
            // ToolStripSave
            // 
            ToolStripSave.Name = "ToolStripSave";
            ToolStripSave.Size = new Size(180, 22);
            ToolStripSave.Text = "저장";
            ToolStripSave.Click += ToolStripSave_Click;
            // 
            // ToolStripExit
            // 
            ToolStripExit.Name = "ToolStripExit";
            ToolStripExit.Size = new Size(180, 22);
            ToolStripExit.Text = "종료";
            ToolStripExit.Click += ToolStripExit_Click;
            // 
            // ToolStripCopy
            // 
            ToolStripCopy.Name = "ToolStripCopy";
            ToolStripCopy.Size = new Size(180, 22);
            ToolStripCopy.Text = "복사";
            ToolStripCopy.Click += ToolStripCopy_Click;
            // 
            // ToolStripPaste
            // 
            ToolStripPaste.Name = "ToolStripPaste";
            ToolStripPaste.Size = new Size(180, 22);
            ToolStripPaste.Text = "붙여넣기";
            ToolStripPaste.Click += ToolStripPaste_Click;
            // 
            // ToolStripCut
            // 
            ToolStripCut.Name = "ToolStripCut";
            ToolStripCut.Size = new Size(180, 22);
            ToolStripCut.Text = "잘라내기";
            ToolStripCut.Click += ToolStripCut_Click;
            // 
            // lbResult
            // 
            lbResult.AutoSize = true;
            lbResult.Font = new Font("맑은 고딕", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            lbResult.Location = new Point(12, 252);
            lbResult.Name = "lbResult";
            lbResult.Size = new Size(265, 40);
            lbResult.TabIndex = 2;
            lbResult.Text = "결과를 출력합니다.";
            // 
            // Test4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(614, 561);
            ContextMenuStrip = contextMenuStrip1;
            Controls.Add(lbResult);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Test4";
            Text = "Test4";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem ToolStripFile;
        private ToolStripMenuItem ToolStripNew;
        private ToolStripMenuItem ToolStripOpen;
        private ToolStripMenuItem ToolStripSave;
        private ToolStripMenuItem ToolStripExit;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem ToolStripCopy;
        private ToolStripMenuItem ToolStripPaste;
        private ToolStripMenuItem ToolStripCut;
        private Label lbResult;
    }
}