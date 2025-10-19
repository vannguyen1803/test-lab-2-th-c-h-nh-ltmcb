namespace TH2
{
    partial class Bai2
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
            btn_doc = new Button();
            btn_thoat = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            tb_name = new TextBox();
            tb_size = new TextBox();
            tb_url = new TextBox();
            tb_line = new TextBox();
            tb_word = new TextBox();
            tb_char = new TextBox();
            rtb_result = new RichTextBox();
            SuspendLayout();
            // 
            // btn_doc
            // 
            btn_doc.BackColor = Color.PowderBlue;
            btn_doc.Font = new Font("Segoe UI", 14F);
            btn_doc.Location = new Point(12, 12);
            btn_doc.Name = "btn_doc";
            btn_doc.Size = new Size(360, 40);
            btn_doc.TabIndex = 0;
            btn_doc.Text = "Đọc file";
            btn_doc.UseVisualStyleBackColor = false;
            btn_doc.Click += btn_doc_Click;
            // 
            // btn_thoat
            // 
            btn_thoat.BackColor = Color.Chartreuse;
            btn_thoat.Font = new Font("Segoe UI", 12F);
            btn_thoat.ForeColor = SystemColors.ControlText;
            btn_thoat.Location = new Point(28, 398);
            btn_thoat.Name = "btn_thoat";
            btn_thoat.Size = new Size(324, 40);
            btn_thoat.TabIndex = 1;
            btn_thoat.Text = "Thoát";
            btn_thoat.UseVisualStyleBackColor = false;
            btn_thoat.Click += btn_thoat_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(50, 74);
            label1.Name = "label1";
            label1.Size = new Size(73, 20);
            label1.TabIndex = 2;
            label1.Text = "File name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(87, 126);
            label2.Name = "label2";
            label2.Size = new Size(36, 20);
            label2.TabIndex = 3;
            label2.Text = "Size";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(88, 181);
            label3.Name = "label3";
            label3.Size = new Size(35, 20);
            label3.TabIndex = 4;
            label3.Text = "URL";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(46, 237);
            label4.Name = "label4";
            label4.Size = new Size(77, 20);
            label4.TabIndex = 5;
            label4.Text = "Line count";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(37, 292);
            label5.Name = "label5";
            label5.Size = new Size(86, 20);
            label5.TabIndex = 6;
            label5.Text = "Word count";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(10, 348);
            label6.Name = "label6";
            label6.Size = new Size(113, 20);
            label6.TabIndex = 7;
            label6.Text = "Character count";
            // 
            // tb_name
            // 
            tb_name.Location = new Point(133, 67);
            tb_name.Name = "tb_name";
            tb_name.Size = new Size(219, 27);
            tb_name.TabIndex = 8;
            // 
            // tb_size
            // 
            tb_size.Location = new Point(133, 123);
            tb_size.Name = "tb_size";
            tb_size.Size = new Size(219, 27);
            tb_size.TabIndex = 9;
            // 
            // tb_url
            // 
            tb_url.Location = new Point(133, 178);
            tb_url.Name = "tb_url";
            tb_url.Size = new Size(219, 27);
            tb_url.TabIndex = 10;
            // 
            // tb_line
            // 
            tb_line.Location = new Point(133, 233);
            tb_line.Name = "tb_line";
            tb_line.Size = new Size(219, 27);
            tb_line.TabIndex = 11;
            // 
            // tb_word
            // 
            tb_word.Location = new Point(133, 288);
            tb_word.Name = "tb_word";
            tb_word.Size = new Size(219, 27);
            tb_word.TabIndex = 12;
            // 
            // tb_char
            // 
            tb_char.Location = new Point(133, 341);
            tb_char.Name = "tb_char";
            tb_char.Size = new Size(219, 27);
            tb_char.TabIndex = 13;
            // 
            // rtb_result
            // 
            rtb_result.Location = new Point(378, 37);
            rtb_result.Name = "rtb_result";
            rtb_result.Size = new Size(410, 376);
            rtb_result.TabIndex = 14;
            rtb_result.Text = "";
            // 
            // Bai2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rtb_result);
            Controls.Add(tb_char);
            Controls.Add(tb_word);
            Controls.Add(tb_line);
            Controls.Add(tb_url);
            Controls.Add(tb_size);
            Controls.Add(tb_name);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btn_thoat);
            Controls.Add(btn_doc);
            Name = "Bai2";
            Text = "Bai2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_doc;
        private Button btn_thoat;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox tb_name;
        private TextBox tb_size;
        private TextBox tb_url;
        private TextBox tb_line;
        private TextBox tb_word;
        private TextBox tb_char;
        private RichTextBox rtb_result;
    }
}