namespace FirstForm
{
    partial class Form026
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form026));
            btnPlay = new Button();
            btnStop = new Button();
            axWindowsMediaPlayer1 = new AxWMPLib.AxWindowsMediaPlayer();
            ((System.ComponentModel.ISupportInitialize)axWindowsMediaPlayer1).BeginInit();
            SuspendLayout();
            // 
            // btnPlay
            // 
            btnPlay.Location = new Point(279, 103);
            btnPlay.Margin = new Padding(4, 4, 4, 4);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(153, 113);
            btnPlay.TabIndex = 0;
            btnPlay.Text = "재생";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(279, 253);
            btnStop.Margin = new Padding(4, 4, 4, 4);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(153, 113);
            btnStop.TabIndex = 0;
            btnStop.Text = "정지";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // axWindowsMediaPlayer1
            // 
            axWindowsMediaPlayer1.Enabled = true;
            axWindowsMediaPlayer1.Location = new Point(194, 432);
            axWindowsMediaPlayer1.Name = "axWindowsMediaPlayer1";
            axWindowsMediaPlayer1.OcxState = (AxHost.State)resources.GetObject("axWindowsMediaPlayer1.OcxState");
            axWindowsMediaPlayer1.Size = new Size(354, 88);
            axWindowsMediaPlayer1.TabIndex = 1;
            // 
            // Form026
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(789, 748);
            Controls.Add(axWindowsMediaPlayer1);
            Controls.Add(btnStop);
            Controls.Add(btnPlay);
            Margin = new Padding(4, 4, 4, 4);
            Name = "Form026";
            Text = "Form026";
            ((System.ComponentModel.ISupportInitialize)axWindowsMediaPlayer1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnPlay;
        private Button btnStop;
        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayer1;
    }
}