namespace FirstForm
{
    partial class Modal1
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
            btn_modal = new Button();
            text_result = new TextBox();
            SuspendLayout();
            // 
            // btn_modal
            // 
            btn_modal.Location = new Point(184, 73);
            btn_modal.Name = "btn_modal";
            btn_modal.Size = new Size(226, 113);
            btn_modal.TabIndex = 0;
            btn_modal.Text = "모달대화상자";
            btn_modal.UseVisualStyleBackColor = true;
            btn_modal.Click += btn_modal_Click;
            // 
            // text_result
            // 
            text_result.Location = new Point(184, 234);
            text_result.Name = "text_result";
            text_result.Size = new Size(226, 23);
            text_result.TabIndex = 1;
            // 
            // Modal1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(614, 361);
            Controls.Add(text_result);
            Controls.Add(btn_modal);
            Name = "Modal1";
            Text = "Modal1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_modal;
        private TextBox text_result;
    }
}