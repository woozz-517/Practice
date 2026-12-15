namespace MySQL_EX1
{
    partial class formMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gbPhoneBook = new GroupBox();
            textBoxPhone = new TextBox();
            textBoxName = new TextBox();
            lbPhone = new Label();
            lbName = new Label();
            gbPhoneBookManagement = new GroupBox();
            listViewPhoneBook = new ListView();
            colId = new ColumnHeader();
            colName = new ColumnHeader();
            colPhone = new ColumnHeader();
            buttonSelect = new Button();
            buttonDelete = new Button();
            buttonUpdate = new Button();
            buttonInsert = new Button();
            gbPhoneBook.SuspendLayout();
            gbPhoneBookManagement.SuspendLayout();
            SuspendLayout();
            // 
            // gbPhoneBook
            // 
            gbPhoneBook.Controls.Add(textBoxPhone);
            gbPhoneBook.Controls.Add(textBoxName);
            gbPhoneBook.Controls.Add(lbPhone);
            gbPhoneBook.Controls.Add(lbName);
            gbPhoneBook.Location = new Point(70, 12);
            gbPhoneBook.Name = "gbPhoneBook";
            gbPhoneBook.Size = new Size(244, 110);
            gbPhoneBook.TabIndex = 0;
            gbPhoneBook.TabStop = false;
            gbPhoneBook.Text = "연락처";
            // 
            // textBoxPhone
            // 
            textBoxPhone.Location = new Point(53, 62);
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(164, 23);
            textBoxPhone.TabIndex = 1;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(53, 29);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(164, 23);
            textBoxName.TabIndex = 1;
            // 
            // lbPhone
            // 
            lbPhone.AutoSize = true;
            lbPhone.Location = new Point(16, 65);
            lbPhone.Name = "lbPhone";
            lbPhone.Size = new Size(31, 15);
            lbPhone.TabIndex = 0;
            lbPhone.Text = "번호";
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.Location = new Point(16, 32);
            lbName.Name = "lbName";
            lbName.Size = new Size(31, 15);
            lbName.TabIndex = 0;
            lbName.Text = "이름";
            // 
            // gbPhoneBookManagement
            // 
            gbPhoneBookManagement.Controls.Add(listViewPhoneBook);
            gbPhoneBookManagement.Controls.Add(buttonSelect);
            gbPhoneBookManagement.Controls.Add(buttonDelete);
            gbPhoneBookManagement.Controls.Add(buttonUpdate);
            gbPhoneBookManagement.Controls.Add(buttonInsert);
            gbPhoneBookManagement.Location = new Point(17, 137);
            gbPhoneBookManagement.Name = "gbPhoneBookManagement";
            gbPhoneBookManagement.Size = new Size(355, 412);
            gbPhoneBookManagement.TabIndex = 1;
            gbPhoneBookManagement.TabStop = false;
            gbPhoneBookManagement.Text = "연락처 관리";
            // 
            // listViewPhoneBook
            // 
            listViewPhoneBook.Columns.AddRange(new ColumnHeader[] { colId, colName, colPhone });
            listViewPhoneBook.FullRowSelect = true;
            listViewPhoneBook.GridLines = true;
            listViewPhoneBook.Location = new Point(6, 79);
            listViewPhoneBook.MultiSelect = false;
            listViewPhoneBook.Name = "listViewPhoneBook";
            listViewPhoneBook.Size = new Size(342, 327);
            listViewPhoneBook.TabIndex = 1;
            listViewPhoneBook.UseCompatibleStateImageBehavior = false;
            listViewPhoneBook.View = View.Details;
            listViewPhoneBook.SelectedIndexChanged += listViewPhoneBook_SelectedIndexChanged;
            // 
            // colId
            // 
            colId.Text = "ID";
            colId.Width = 70;
            // 
            // colName
            // 
            colName.Text = "Name";
            colName.Width = 112;
            // 
            // colPhone
            // 
            colPhone.Text = "Phone";
            colPhone.Width = 160;
            // 
            // buttonSelect
            // 
            buttonSelect.Location = new Point(273, 25);
            buttonSelect.Name = "buttonSelect";
            buttonSelect.Size = new Size(75, 48);
            buttonSelect.TabIndex = 0;
            buttonSelect.Text = "조회";
            buttonSelect.UseVisualStyleBackColor = true;
            buttonSelect.Click += buttonSelect_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(184, 25);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(75, 48);
            buttonDelete.TabIndex = 0;
            buttonDelete.Text = "삭제";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(95, 25);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(75, 48);
            buttonUpdate.TabIndex = 0;
            buttonUpdate.Text = "수정";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // buttonInsert
            // 
            buttonInsert.Location = new Point(6, 25);
            buttonInsert.Name = "buttonInsert";
            buttonInsert.Size = new Size(75, 48);
            buttonInsert.TabIndex = 0;
            buttonInsert.Text = "추가";
            buttonInsert.UseVisualStyleBackColor = true;
            buttonInsert.Click += buttonInsert_Click;
            // 
            // formMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 561);
            Controls.Add(gbPhoneBookManagement);
            Controls.Add(gbPhoneBook);
            Name = "formMain";
            Text = "MySQL Ex1";
            gbPhoneBook.ResumeLayout(false);
            gbPhoneBook.PerformLayout();
            gbPhoneBookManagement.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbPhoneBook;
        private TextBox textBoxPhone;
        private TextBox textBoxName;
        private Label lbPhone;
        private Label lbName;
        private GroupBox gbPhoneBookManagement;
        private ListView listViewPhoneBook;
        private Button buttonSelect;
        private Button buttonDelete;
        private Button buttonUpdate;
        private Button buttonInsert;
        private ColumnHeader colId;
        private ColumnHeader colName;
        private ColumnHeader colPhone;
    }
}
