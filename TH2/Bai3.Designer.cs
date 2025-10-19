namespace TH2
{
    partial class Bai3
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
            tb_result = new TextBox();
            btn_docfile = new Button();
            btn_ghifile = new Button();
            SuspendLayout();
            // 
            // tb_result
            // 
            tb_result.Location = new Point(336, 68);
            tb_result.Multiline = true;
            tb_result.Name = "tb_result";
            tb_result.ReadOnly = true;
            tb_result.Size = new Size(376, 318);
            tb_result.TabIndex = 0;
            // 
            // btn_docfile
            // 
            btn_docfile.Font = new Font("Segoe UI", 15F);
            btn_docfile.Location = new Point(57, 81);
            btn_docfile.Name = "btn_docfile";
            btn_docfile.Size = new Size(175, 78);
            btn_docfile.TabIndex = 1;
            btn_docfile.Text = "Đọc File";
            btn_docfile.UseVisualStyleBackColor = true;
            btn_docfile.Click += btn_docfile_Click;
            // 
            // btn_ghifile
            // 
            btn_ghifile.Font = new Font("Segoe UI", 15F);
            btn_ghifile.Location = new Point(57, 209);
            btn_ghifile.Name = "btn_ghifile";
            btn_ghifile.Size = new Size(175, 78);
            btn_ghifile.TabIndex = 2;
            btn_ghifile.Text = "Ghi File";
            btn_ghifile.UseVisualStyleBackColor = true;
            btn_ghifile.Click += btn_ghifile_Click;
            // 
            // Bai3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_ghifile);
            Controls.Add(btn_docfile);
            Controls.Add(tb_result);
            Name = "Bai3";
            Text = "Bai3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tb_result;
        private Button btn_docfile;
        private Button btn_ghifile;
    }
}