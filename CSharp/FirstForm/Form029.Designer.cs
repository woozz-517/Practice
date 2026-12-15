namespace FirstForm
{
    partial class Form029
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
            ToolStripFile = new ToolStripMenuItem();
            ToolStripNew = new ToolStripMenuItem();
            ToolStripOpen = new ToolStripMenuItem();
            ToolStripSave = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            ToolStripExit = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuCa = new ToolStripMenuItem();
            toolStripMenuPi = new ToolStripMenuItem();
            toolStripMenuNote = new ToolStripMenuItem();
            lbResult = new Label();
            textBox1 = new TextBox();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { ToolStripFile, toolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(614, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // ToolStripFile
            // 
            ToolStripFile.DropDownItems.AddRange(new ToolStripItem[] { ToolStripNew, ToolStripOpen, ToolStripSave, toolStripSeparator1, ToolStripExit });
            ToolStripFile.Name = "ToolStripFile";
            ToolStripFile.Size = new Size(43, 20);
            ToolStripFile.Text = "파일";
            // 
            // ToolStripNew
            // 
            ToolStripNew.Name = "ToolStripNew";
            ToolStripNew.ShortcutKeys = Keys.Control | Keys.N;
            ToolStripNew.Size = new Size(177, 22);
            ToolStripNew.Text = "새로만들기";
            ToolStripNew.Click += ToolStripNew_Click;
            // 
            // ToolStripOpen
            // 
            ToolStripOpen.Name = "ToolStripOpen";
            ToolStripOpen.ShortcutKeys = Keys.Control | Keys.O;
            ToolStripOpen.Size = new Size(177, 22);
            ToolStripOpen.Text = "열기";
            ToolStripOpen.Click += ToolStripOpen_Click;
            // 
            // ToolStripSave
            // 
            ToolStripSave.Name = "ToolStripSave";
            ToolStripSave.ShortcutKeys = Keys.Control | Keys.S;
            ToolStripSave.Size = new Size(177, 22);
            ToolStripSave.Text = "저장";
            ToolStripSave.Click += ToolStripSave_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(174, 6);
            // 
            // ToolStripExit
            // 
            ToolStripExit.Name = "ToolStripExit";
            ToolStripExit.Size = new Size(177, 22);
            ToolStripExit.Text = "종료";
            ToolStripExit.Click += ToolStripExit_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuCa, toolStripMenuPi, toolStripMenuNote });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(67, 20);
            toolStripMenuItem1.Text = "프로그램";
            // 
            // toolStripMenuCa
            // 
            toolStripMenuCa.Name = "toolStripMenuCa";
            toolStripMenuCa.Size = new Size(110, 22);
            toolStripMenuCa.Text = "계산기";
            toolStripMenuCa.Click += toolStripMenuCa_Click;
            // 
            // toolStripMenuPi
            // 
            toolStripMenuPi.Name = "toolStripMenuPi";
            toolStripMenuPi.Size = new Size(110, 22);
            toolStripMenuPi.Text = "그림판";
            toolStripMenuPi.Click += toolStripMenuPi_Click;
            // 
            // toolStripMenuNote
            // 
            toolStripMenuNote.Name = "toolStripMenuNote";
            toolStripMenuNote.Size = new Size(110, 22);
            toolStripMenuNote.Text = "메모장";
            toolStripMenuNote.Click += toolStripMenuNote_Click;
            // 
            // lbResult
            // 
            lbResult.AutoSize = true;
            lbResult.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lbResult.Location = new Point(12, 167);
            lbResult.Name = "lbResult";
            lbResult.Size = new Size(148, 21);
            lbResult.TabIndex = 1;
            lbResult.Text = "결과를 출력합니다.";
            // 
            // textBox1
            // 
            textBox1.Dock = DockStyle.Fill;
            textBox1.Location = new Point(0, 24);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(614, 537);
            textBox1.TabIndex = 2;
            // 
            // Form029
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(614, 561);
            Controls.Add(textBox1);
            Controls.Add(lbResult);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form029";
            Text = "Form029";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem ToolStripFile;
        private ToolStripMenuItem ToolStripNew;
        private ToolStripMenuItem ToolStripOpen;
        private ToolStripMenuItem ToolStripSave;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem ToolStripExit;
        private Label lbResult;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuCa;
        private ToolStripMenuItem toolStripMenuPi;
        private ToolStripMenuItem toolStripMenuNote;
        private TextBox textBox1;
    }
}