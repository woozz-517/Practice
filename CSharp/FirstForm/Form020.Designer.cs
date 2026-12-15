namespace FirstForm
{
    partial class Form020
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
            listView1 = new ListView();
            chName = new ColumnHeader();
            chPhone = new ColumnHeader();
            chOrg = new ColumnHeader();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            tbName = new TextBox();
            tbPhone = new TextBox();
            tbOrg = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnChange = new Button();
            btnInsert = new Button();
            SuspendLayout();
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { chName, chPhone, chOrg });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(12, 129);
            listView1.Name = "listView1";
            listView1.Size = new Size(590, 270);
            listView1.TabIndex = 0;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // chName
            // 
            chName.Text = "이름";
            chName.Width = 150;
            // 
            // chPhone
            // 
            chPhone.Text = "휴대폰";
            chPhone.Width = 200;
            // 
            // chOrg
            // 
            chOrg.Text = "소속";
            chOrg.Width = 150;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 1;
            label1.Text = "이름 : ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 55);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 1;
            label2.Text = "휴대폰 : ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 101);
            label3.Name = "label3";
            label3.Size = new Size(42, 15);
            label3.TabIndex = 1;
            label3.Text = "소속 : ";
            // 
            // tbName
            // 
            tbName.Location = new Point(74, 6);
            tbName.Name = "tbName";
            tbName.Size = new Size(416, 23);
            tbName.TabIndex = 2;
            // 
            // tbPhone
            // 
            tbPhone.Location = new Point(74, 52);
            tbPhone.Name = "tbPhone";
            tbPhone.Size = new Size(416, 23);
            tbPhone.TabIndex = 2;
            // 
            // tbOrg
            // 
            tbOrg.Location = new Point(74, 98);
            tbOrg.Name = "tbOrg";
            tbOrg.Size = new Size(416, 23);
            tbOrg.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(513, 7);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "입력";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(513, 36);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "삭제";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnChange
            // 
            btnChange.Location = new Point(513, 65);
            btnChange.Name = "btnChange";
            btnChange.Size = new Size(75, 23);
            btnChange.TabIndex = 3;
            btnChange.Text = "수정";
            btnChange.UseVisualStyleBackColor = true;
            btnChange.Click += btnChange_Click;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(513, 94);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(75, 23);
            btnInsert.TabIndex = 3;
            btnInsert.Text = "삽입";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // Form020
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(614, 411);
            Controls.Add(btnInsert);
            Controls.Add(btnChange);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(tbOrg);
            Controls.Add(tbPhone);
            Controls.Add(tbName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(listView1);
            Name = "Form020";
            Text = "Form020";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView listView1;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox tbName;
        private TextBox tbPhone;
        private TextBox tbOrg;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnChange;
        private Button btnInsert;
        private ColumnHeader chName;
        private ColumnHeader chPhone;
        private ColumnHeader chOrg;
    }
}