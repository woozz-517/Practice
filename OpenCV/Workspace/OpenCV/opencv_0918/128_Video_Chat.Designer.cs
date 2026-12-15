namespace opencv_0918
{
    partial class _128_Video_Chat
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
            pictureBox1 = new PictureBox();
            btn_Toggle = new Button();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(32, 10);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(640, 480);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // btn_Toggle
            // 
            btn_Toggle.BackColor = Color.Khaki;
            btn_Toggle.FlatStyle = FlatStyle.Flat;
            btn_Toggle.Font = new Font("맑은 고딕", 18F, FontStyle.Bold, GraphicsUnit.Point, 129);
            btn_Toggle.ForeColor = Color.Tomato;
            btn_Toggle.Location = new Point(572, 498);
            btn_Toggle.Name = "btn_Toggle";
            btn_Toggle.Size = new Size(194, 81);
            btn_Toggle.TabIndex = 5;
            btn_Toggle.UseVisualStyleBackColor = false;
            btn_Toggle.Click += btn_Toggle_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(678, 10);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(640, 480);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // _128_Video_Chat
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1334, 611);
            Controls.Add(pictureBox2);
            Controls.Add(btn_Toggle);
            Controls.Add(pictureBox1);
            Name = "_128_Video_Chat";
            Text = "_128_Video_Chat";
            FormClosing += _128_Video_Chat_FormClosing;
            Load += _128_Video_Chat_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btn_Toggle;
        private PictureBox pictureBox2;
    }
}