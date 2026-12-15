namespace opencv_0918
{
    partial class _127_VideoCapture_async_Invoke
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
            btn_Toggle = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btn_Toggle
            // 
            btn_Toggle.BackColor = Color.Khaki;
            btn_Toggle.FlatStyle = FlatStyle.Flat;
            btn_Toggle.Font = new Font("맑은 고딕", 18F, FontStyle.Bold, GraphicsUnit.Point, 129);
            btn_Toggle.ForeColor = Color.Tomato;
            btn_Toggle.Location = new Point(287, 510);
            btn_Toggle.Name = "btn_Toggle";
            btn_Toggle.Size = new Size(194, 81);
            btn_Toggle.TabIndex = 2;
            btn_Toggle.UseVisualStyleBackColor = false;
            btn_Toggle.Click += this.btn_Toggle_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(32, 33);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(705, 431);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // _127_VideoCapture_async_Invoke
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(768, 622);
            Controls.Add(pictureBox1);
            Controls.Add(btn_Toggle);
            Name = "_127_VideoCapture_async_Invoke";
            Text = "_127_VideoCapture_async_Invoke";
            FormClosing += _127_VideoCapture_async_Invoke_FormClosing;
            Load += _127_VideoCapture_async_Invoke_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btn_Toggle;
        private PictureBox pictureBox1;
    }
}