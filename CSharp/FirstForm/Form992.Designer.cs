namespace FirstForm
{
    partial class Form992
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
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuCa = new ToolStripMenuItem();
            toolStripMenuPi = new ToolStripMenuItem();
            toolStripMenuNote = new ToolStripMenuItem();
            lbResult = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            ToolStripCopy = new ToolStripMenuItem();
            ToolStripPaste = new ToolStripMenuItem();
            ToolStripCut = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            toolStripMenuItem2 = new ToolStripMenuItem();
            toolStripMenu_Front = new ToolStripMenuItem();
            toolStripMenu_Back = new ToolStripMenuItem();
            toolStripMenu_Font = new ToolStripMenuItem();
            textBox1 = new TextBox();
            btn_Result = new Button();
            menuStrip1.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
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
            ToolStripExit.ShortcutKeys = Keys.Control | Keys.E;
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
            lbResult.Font = new Font("맑은 고딕", 18F, FontStyle.Regular, GraphicsUnit.Point);
            lbResult.Location = new Point(12, 312);
            lbResult.Name = "lbResult";
            lbResult.Size = new Size(214, 32);
            lbResult.TabIndex = 1;
            lbResult.Text = "결과를 출력합니다";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { ToolStripCopy, ToolStripPaste, ToolStripCut, toolStripSeparator2, toolStripMenuItem2, toolStripMenu_Font });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(123, 120);
            // 
            // ToolStripCopy
            // 
            ToolStripCopy.Name = "ToolStripCopy";
            ToolStripCopy.Size = new Size(122, 22);
            ToolStripCopy.Text = "복사";
            ToolStripCopy.Click += ToolStripCopy_Click;
            // 
            // ToolStripPaste
            // 
            ToolStripPaste.Name = "ToolStripPaste";
            ToolStripPaste.Size = new Size(122, 22);
            ToolStripPaste.Text = "붙여넣기";
            ToolStripPaste.Click += ToolStripPaste_Click;
            // 
            // ToolStripCut
            // 
            ToolStripCut.Name = "ToolStripCut";
            ToolStripCut.Size = new Size(122, 22);
            ToolStripCut.Text = "잘라내기";
            ToolStripCut.Click += ToolStripCut_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(119, 6);
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenu_Front, toolStripMenu_Back });
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(122, 22);
            toolStripMenuItem2.Text = "Color";
            // 
            // toolStripMenu_Front
            // 
            toolStripMenu_Front.Name = "toolStripMenu_Front";
            toolStripMenu_Front.Size = new Size(102, 22);
            toolStripMenu_Front.Text = "Front";
            toolStripMenu_Front.Click += toolStripMenu_Front_Click;
            // 
            // toolStripMenu_Back
            // 
            toolStripMenu_Back.Name = "toolStripMenu_Back";
            toolStripMenu_Back.Size = new Size(102, 22);
            toolStripMenu_Back.Text = "Back";
            toolStripMenu_Back.Click += toolStripMenu_Back_Click;
            // 
            // toolStripMenu_Font
            // 
            toolStripMenu_Font.Name = "toolStripMenu_Font";
            toolStripMenu_Font.Size = new Size(122, 22);
            toolStripMenu_Font.Text = "Font";
            toolStripMenu_Font.Click += toolStripMenu_Font_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(238, 24);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(376, 237);
            textBox1.TabIndex = 2;
            // 
            // btn_Result
            // 
            btn_Result.Location = new Point(238, 312);
            btn_Result.Name = "btn_Result";
            btn_Result.Size = new Size(376, 100);
            btn_Result.TabIndex = 3;
            btn_Result.Text = "결과 버튼";
            btn_Result.UseVisualStyleBackColor = true;
            // 
            // Form992
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(614, 561);
            ContextMenuStrip = contextMenuStrip1;
            Controls.Add(btn_Result);
            Controls.Add(textBox1);
            Controls.Add(lbResult);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form992";
            Text = "Form992";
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
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuCa;
        private ToolStripMenuItem toolStripMenuPi;
        private ToolStripMenuItem toolStripMenuNote;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox textBox1;
        private ToolStripMenuItem ToolStripCopy;
        private ToolStripMenuItem ToolStripPaste;
        private ToolStripMenuItem ToolStripCut;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem toolStripMenu_Front;
        private ToolStripMenuItem toolStripMenu_Back;
        private ToolStripMenuItem toolStripMenu_Font;
        private Button btn_Result;
    }
}