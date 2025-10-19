namespace TH2
{
    partial class Bai1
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
            btn_docfile = new Button();
            btn_ghi = new Button();
            rtb_result = new RichTextBox();
            SuspendLayout();
            // 
            // btn_docfile
            // 
            btn_docfile.BackColor = Color.Azure;
            btn_docfile.Font = new Font("Segoe UI", 16F);
            btn_docfile.ForeColor = SystemColors.MenuHighlight;
            btn_docfile.Location = new Point(51, 82);
            btn_docfile.Name = "btn_docfile";
            btn_docfile.Size = new Size(181, 79);
            btn_docfile.TabIndex = 1;
            btn_docfile.Text = "Đọc file";
            btn_docfile.UseVisualStyleBackColor = false;
            btn_docfile.Click += btn_docfile_Click;
            // 
            // btn_ghi
            // 
            btn_ghi.BackColor = Color.Azure;
            btn_ghi.Font = new Font("Segoe UI", 16F);
            btn_ghi.ForeColor = SystemColors.MenuHighlight;
            btn_ghi.Location = new Point(51, 188);
            btn_ghi.Name = "btn_ghi";
            btn_ghi.Size = new Size(181, 79);
            btn_ghi.TabIndex = 2;
            btn_ghi.Text = "Ghi file";
            btn_ghi.UseVisualStyleBackColor = false;
            btn_ghi.Click += btn_ghi_Click;
            // 
            // rtb_result
            // 
            rtb_result.Location = new Point(289, 63);
            rtb_result.Name = "rtb_result";
            rtb_result.Size = new Size(499, 332);
            rtb_result.TabIndex = 3;
            rtb_result.Text = "";
            // 
            // Bai1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rtb_result);
            Controls.Add(btn_ghi);
            Controls.Add(btn_docfile);
            Name = "Bai1";
            Text = "Bai1";
            ResumeLayout(false);
        }

        #endregion
        private Button btn_docfile;
        private Button btn_ghi;
        private RichTextBox rtb_result;
    }
}