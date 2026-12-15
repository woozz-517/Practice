namespace FirstForm
{
    partial class Form991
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
            ToolStripFile = new ToolStripMenuItem();
            ToolStripNew = new ToolStripMenuItem();
            ToolStripOpen = new ToolStripMenuItem();
            ToolStripSave = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            ToolStripExit = new ToolStripMenuItem();
            toolStripMenu1 = new ToolStripMenuItem();
            toolStripMenuCa = new ToolStripMenuItem();
            toolStripMenuPi = new ToolStripMenuItem();
            toolStripMenuNote = new ToolStripMenuItem();
            lbResult = new Label();
            textBox1 = new TextBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            ToolStripCopy = new ToolStripMenuItem();
            ToolStripPaste = new ToolStripMenuItem();
            ToolStripCut = new ToolStripMenuItem();
            lbResult2 = new Label();
            toolStripSeparator2 = new ToolStripSeparator();
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenu_Font = new ToolStripMenuItem();
            toolStripMenu_Front = new ToolStripMenuItem();
            toolStripMenu_Back = new ToolStripMenuItem();
            btnResult = new Button();
            menuStrip1.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { ToolStripFile, toolStripMenu1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(612, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // ToolStripFile
            // 
            ToolStripFile.DropDownItems.AddRange(new ToolStripItem[] { ToolStripNew, ToolStripOpen, ToolStripSave, toolStripSeparator1, ToolStripExit });
            ToolStripFile.Name = "ToolStripFile";
            ToolStripFile.Size = new Size(53, 24);
            ToolStripFile.Text = "파일";
            // 
            // ToolStripNew
            // 
            ToolStripNew.Name = "ToolStripNew";
            ToolStripNew.ShortcutKeys = Keys.Control | Keys.N;
            ToolStripNew.Size = new Size(222, 26);
            ToolStripNew.Text = "새로만들기";
            ToolStripNew.Click += ToolStripNew_Click;
            // 
            // ToolStripOpen
            // 
            ToolStripOpen.Name = "ToolStripOpen";
            ToolStripOpen.ShortcutKeys = Keys.Control | Keys.O;
            ToolStripOpen.Size = new Size(222, 26);
            ToolStripOpen.Text = "열기";
            ToolStripOpen.Click += ToolStripOpen_Click;
            // 
            // ToolStripSave
            // 
            ToolStripSave.Name = "ToolStripSave";
            ToolStripSave.ShortcutKeys = Keys.Control | Keys.S;
            ToolStripSave.Size = new Size(222, 26);
            ToolStripSave.Text = "저장";
            ToolStripSave.Click += ToolStripSave_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(219, 6);
            // 
            // ToolStripExit
            // 
            ToolStripExit.Name = "ToolStripExit";
            ToolStripExit.ShortcutKeys = Keys.Control | Keys.E;
            ToolStripExit.Size = new Size(222, 26);
            ToolStripExit.Text = "종료";
            ToolStripExit.Click += ToolStripExit_Click;
            // 
            // toolStripMenu1
            // 
            toolStripMenu1.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuCa, toolStripMenuPi, toolStripMenuNote });
            toolStripMenu1.Name = "toolStripMenu1";
            toolStripMenu1.Size = new Size(83, 24);
            toolStripMenu1.Text = "프로그램";
            // 
            // toolStripMenuCa
            // 
            toolStripMenuCa.Name = "toolStripMenuCa";
            toolStripMenuCa.Size = new Size(224, 26);
            toolStripMenuCa.Text = "계산기";
            toolStripMenuCa.Click += toolStripMenuCa_Click;
            // 
            // toolStripMenuPi
            // 
            toolStripMenuPi.Name = "toolStripMenuPi";
            toolStripMenuPi.Size = new Size(224, 26);
            toolStripMenuPi.Text = "그림판";
            toolStripMenuPi.Click += toolStripMenuPi_Click;
            // 
            // toolStripMenuNote
            // 
            toolStripMenuNote.Name = "toolStripMenuNote";
            toolStripMenuNote.Size = new Size(224, 26);
            toolStripMenuNote.Text = "메모장";
            toolStripMenuNote.Click += toolStripMenuNote_Click;
            // 
            // lbResult
            // 
            lbResult.AutoSize = true;
            lbResult.Font = new Font("맑은 고딕", 18F, FontStyle.Regular, GraphicsUnit.Point);
            lbResult.Location = new Point(12, 283);
            lbResult.Name = "lbResult";
            lbResult.Size = new Size(269, 41);
            lbResult.TabIndex = 1;
            lbResult.Text = "결과를 출력합니다";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(273, 28);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(339, 232);
            textBox1.TabIndex = 2;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { ToolStripCopy, ToolStripPaste, ToolStripCut, toolStripSeparator2, toolStripMenuItem1, toolStripMenu_Font });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(211, 158);
            // 
            // ToolStripCopy
            // 
            ToolStripCopy.Name = "ToolStripCopy";
            ToolStripCopy.Size = new Size(210, 24);
            ToolStripCopy.Text = "복사";
            ToolStripCopy.Click += ToolStripCopy_Click;
            // 
            // ToolStripPaste
            // 
            ToolStripPaste.Name = "ToolStripPaste";
            ToolStripPaste.Size = new Size(210, 24);
            ToolStripPaste.Text = "붙여넣기";
            ToolStripPaste.Click += ToolStripPaste_Click;
            // 
            // ToolStripCut
            // 
            ToolStripCut.Name = "ToolStripCut";
            ToolStripCut.Size = new Size(210, 24);
            ToolStripCut.Text = "잘라내기";
            ToolStripCut.Click += ToolStripCut_Click;
            // 
            // lbResult2
            // 
            lbResult2.AutoSize = true;
            lbResult2.Font = new Font("맑은 고딕", 18F, FontStyle.Regular, GraphicsUnit.Point);
            lbResult2.Location = new Point(12, 336);
            lbResult2.Name = "lbResult2";
            lbResult2.Size = new Size(269, 41);
            lbResult2.TabIndex = 1;
            lbResult2.Text = "결과를 출력합니다";
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(207, 6);
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenu_Front, toolStripMenu_Back });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(210, 24);
            toolStripMenuItem1.Text = "Color";
            // 
            // toolStripMenu_Font
            // 
            toolStripMenu_Font.Name = "toolStripMenu_Font";
            toolStripMenu_Font.Size = new Size(210, 24);
            toolStripMenu_Font.Text = "Font";
            toolStripMenu_Font.Click += toolStripMenu_Font_Click;
            // 
            // toolStripMenu_Front
            // 
            toolStripMenu_Front.Name = "toolStripMenu_Front";
            toolStripMenu_Front.Size = new Size(224, 26);
            toolStripMenu_Front.Text = "Front";
            toolStripMenu_Front.Click += toolStripMenu_Front_Click;
            // 
            // toolStripMenu_Back
            // 
            toolStripMenu_Back.Name = "toolStripMenu_Back";
            toolStripMenu_Back.Size = new Size(224, 26);
            toolStripMenu_Back.Text = "Back";
            toolStripMenu_Back.Click += toolStripMenu_Back_Click;
            // 
            // btnResult
            // 
            btnResult.Location = new Point(333, 283);
            btnResult.Name = "btnResult";
            btnResult.Size = new Size(267, 108);
            btnResult.TabIndex = 3;
            btnResult.Text = "버튼입니다";
            btnResult.UseVisualStyleBackColor = true;
            // 
            // Form991
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(612, 403);
            ContextMenuStrip = contextMenuStrip1;
            Controls.Add(btnResult);
            Controls.Add(textBox1);
            Controls.Add(lbResult2);
            Controls.Add(lbResult);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form991";
            Text = "Form991";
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
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem ToolStripExit;
        private Label lbResult;
        private ToolStripMenuItem toolStripMenu1;
        private ToolStripMenuItem toolStripMenuCa;
        private ToolStripMenuItem toolStripMenuPi;
        private ToolStripMenuItem toolStripMenuNote;
        private TextBox textBox1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem ToolStripCopy;
        private ToolStripMenuItem ToolStripPaste;
        private ToolStripMenuItem ToolStripCut;
        private Label lbResult2;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenu_Front;
        private ToolStripMenuItem toolStripMenu_Back;
        private ToolStripMenuItem toolStripMenu_Font;
        private Button btnResult;
    }
}