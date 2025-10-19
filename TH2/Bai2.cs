using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TH2
{
    public partial class Bai2 : Form
    {
        public Bai2()
        {
            InitializeComponent();
        }

        private void btn_doc_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string url = ofd.FileName;
                    tb_url.Text = url;

                    string name = ofd.SafeFileName;
                    tb_name.Text = name;

                    string nd = File.ReadAllText(url);
                    rtb_result.Text = nd;

                    FileInfo fileInfo = new FileInfo(url);
                    long size = fileInfo.Length;
                    tb_size.Text = size.ToString();

                    int line_count = File.ReadAllLines(url).Length;
                    tb_line.Text = line_count.ToString();

                    int word_count = nd.Split(new char[] { ' ', '\n', '\r' }).Length;
                    tb_word.Text = word_count.ToString();

                    int char_count = nd.Length;
                    tb_char.Text = char_count.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi đọc file: {ex.Message}", "Cảnh báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
