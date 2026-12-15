namespace FirstForm
{
    partial class Form034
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
            lblClock = new Label();
            btnStart = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lblClock
            // 
            lblClock.AutoSize = true;
            lblClock.Font = new Font("맑은 고딕", 24F, FontStyle.Regular, GraphicsUnit.Point);
            lblClock.Location = new Point(70, 53);
            lblClock.Name = "lblClock";
            lblClock.Size = new Size(159, 45);
            lblClock.TabIndex = 0;
            lblClock.Text = "현재 시간";
            // 
            // btnStart
            // 
            btnStart.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnStart.Location = new Point(156, 129);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(90, 30);
            btnStart.TabIndex = 1;
            btnStart.Text = "시작";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // Form034
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(403, 199);
            Controls.Add(btnStart);
            Controls.Add(lblClock);
            Name = "Form034";
            Text = "Form034";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblClock;
        private Button btnStart;
        private System.Windows.Forms.Timer timer1;
    }
}