namespace FirstForm
{
    partial class Form017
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
            hScrollBar1 = new HScrollBar();
            label1 = new Label();
            progressBar1 = new ProgressBar();
            textBox1 = new TextBox();
            btnStart = new Button();
            btnInitial = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // hScrollBar1
            // 
            hScrollBar1.Location = new Point(49, 32);
            hScrollBar1.Maximum = 50009;
            hScrollBar1.Name = "hScrollBar1";
            hScrollBar1.Size = new Size(424, 50);
            hScrollBar1.TabIndex = 0;
            hScrollBar1.Scroll += hScrollBar1_Scroll;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 14F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(230, 129);
            label1.Name = "label1";
            label1.Size = new Size(63, 25);
            label1.TabIndex = 1;
            label1.Text = "label1";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(49, 195);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(424, 23);
            progressBar1.TabIndex = 2;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(49, 258);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(244, 23);
            textBox1.TabIndex = 3;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(398, 257);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 23);
            btnStart.TabIndex = 4;
            btnStart.Text = "시작";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnInitial
            // 
            btnInitial.Location = new Point(398, 303);
            btnInitial.Name = "btnInitial";
            btnInitial.Size = new Size(75, 23);
            btnInitial.TabIndex = 4;
            btnInitial.Text = "초기화";
            btnInitial.UseVisualStyleBackColor = true;
            btnInitial.Click += btnInitial_Click;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // Form017
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnInitial);
            Controls.Add(btnStart);
            Controls.Add(textBox1);
            Controls.Add(progressBar1);
            Controls.Add(label1);
            Controls.Add(hScrollBar1);
            Name = "Form017";
            Text = "Form017";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private HScrollBar hScrollBar1;
        private Label label1;
        private ProgressBar progressBar1;
        private TextBox textBox1;
        private Button btnStart;
        private Button btnInitial;
        private System.Windows.Forms.Timer timer1;
    }
}