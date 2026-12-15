namespace FirstForm
{
    partial class Test3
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
            text_box = new TextBox();
            btn_show = new Button();
            btn_add = new Button();
            btn_delete = new Button();
            btn_expand = new Button();
            btn_collapse = new Button();
            treeView1 = new TreeView();
            SuspendLayout();
            // 
            // text_box
            // 
            text_box.Location = new Point(447, 12);
            text_box.Multiline = true;
            text_box.Name = "text_box";
            text_box.Size = new Size(155, 67);
            text_box.TabIndex = 1;
            // 
            // btn_show
            // 
            btn_show.Location = new Point(447, 85);
            btn_show.Name = "btn_show";
            btn_show.Size = new Size(155, 53);
            btn_show.TabIndex = 2;
            btn_show.Text = "보기";
            btn_show.UseVisualStyleBackColor = true;
            btn_show.Click += btn_show_Click;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(447, 151);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(155, 53);
            btn_add.TabIndex = 2;
            btn_add.Text = "추가";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(447, 217);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(155, 53);
            btn_delete.TabIndex = 2;
            btn_delete.Text = "삭제";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // btn_expand
            // 
            btn_expand.Location = new Point(447, 283);
            btn_expand.Name = "btn_expand";
            btn_expand.Size = new Size(155, 53);
            btn_expand.TabIndex = 2;
            btn_expand.Text = "확장";
            btn_expand.UseVisualStyleBackColor = true;
            btn_expand.Click += btn_expand_Click;
            // 
            // btn_collapse
            // 
            btn_collapse.Location = new Point(447, 349);
            btn_collapse.Name = "btn_collapse";
            btn_collapse.Size = new Size(155, 53);
            btn_collapse.TabIndex = 2;
            btn_collapse.Text = "축소";
            btn_collapse.UseVisualStyleBackColor = true;
            btn_collapse.Click += btn_collapse_Click;
            // 
            // treeView1
            // 
            treeView1.Location = new Point(12, 12);
            treeView1.Name = "treeView1";
            treeView1.Size = new Size(429, 391);
            treeView1.TabIndex = 3;
            // 
            // Test3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(614, 415);
            Controls.Add(treeView1);
            Controls.Add(btn_collapse);
            Controls.Add(btn_expand);
            Controls.Add(btn_delete);
            Controls.Add(btn_add);
            Controls.Add(btn_show);
            Controls.Add(text_box);
            Name = "Test3";
            Text = "Test3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox text_box;
        private Button btn_show;
        private Button btn_add;
        private Button btn_delete;
        private Button btn_expand;
        private Button btn_collapse;
        private TreeView treeView1;
    }
}