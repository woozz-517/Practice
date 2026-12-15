namespace FirstForm
{
    partial class Form030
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
            contextMenuStrip1 = new ContextMenuStrip(components);
            ToolStripCopy = new ToolStripMenuItem();
            ToolStripPaste = new ToolStripMenuItem();
            ToolStripCut = new ToolStripMenuItem();
            lbResult = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenu_Font = new ToolStripMenuItem();
            toolStripMenu_Front = new ToolStripMenuItem();
            toolStripMenu_Back = new ToolStripMenuItem();
            button1 = new Button();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { ToolStripCopy, ToolStripPaste, ToolStripCut, lbResult, toolStripMenuItem1, toolStripMenu_Font });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(181, 158);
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
            lbResult.Name = "lbResult";
            lbResult.Size = new Size(180, 22);
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenu_Front, toolStripMenu_Back });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(180, 22);
            toolStripMenuItem1.Text = "Color";
            // 
            // toolStripMenu_Font
            // 
            toolStripMenu_Font.Name = "toolStripMenu_Font";
            toolStripMenu_Font.Size = new Size(180, 22);
            toolStripMenu_Font.Text = "Font";
            toolStripMenu_Font.Click += toolStripMenu_Font_Click;
            // 
            // toolStripMenu_Front
            // 
            toolStripMenu_Front.Name = "toolStripMenu_Front";
            toolStripMenu_Front.Size = new Size(180, 22);
            toolStripMenu_Front.Text = "Front";
            toolStripMenu_Front.Click += toolStripMenu_Front_Click;
            // 
            // toolStripMenu_Back
            // 
            toolStripMenu_Back.Name = "toolStripMenu_Back";
            toolStripMenu_Back.Size = new Size(180, 22);
            toolStripMenu_Back.Text = "Back";
            toolStripMenu_Back.Click += toolStripMenu_Back_Click;
            // 
            // button1
            // 
            button1.Location = new Point(123, 159);
            button1.Name = "button1";
            button1.Size = new Size(368, 242);
            button1.TabIndex = 1;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // Form030
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(614, 561);
            ContextMenuStrip = contextMenuStrip1;
            Controls.Add(button1);
            Name = "Form030";
            Text = "Form030";
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem ToolStripCopy;
        private ToolStripMenuItem ToolStripPaste;
        private ToolStripMenuItem ToolStripCut;
        private ToolStripMenuItem lbResult;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenu_Front;
        private ToolStripMenuItem toolStripMenu_Back;
        private ToolStripMenuItem toolStripMenu_Font;
        private Button button1;
    }
}