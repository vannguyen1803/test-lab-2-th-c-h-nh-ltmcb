using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TH2
{
    public partial class Bai3 : Form
    {
        public Bai3()
        {
            InitializeComponent();
        }
        private double Calculate(string s)
        {
            Stack<double> number = new Stack<double>();
            Stack<char> ops = new Stack<char>();

            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == ' ')
                    continue;
                if (char.IsDigit(c))
                {
                    string num = "";
                    while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.'))
                    {
                        num += s[i];
                        i++;
                    }
                    i--;
                    number.Push(double.Parse(num));
                }
                else if (s[i] == '(') ops.Push('(');
                else if (s[i] == ')')
                {
                    while (ops.Peek() != '(')
                        number.Push(ApplyOp(ops.Pop(), number.Pop(), number.Pop()));
                    ops.Pop();
                }
                else
                {
                    while (ops.Count > 0 && Priority(ops.Peek()) >= Priority(s[i]))
                        number.Push(ApplyOp(ops.Pop(), number.Pop(), number.Pop()));
                    ops.Push(s[i]);
                }
            }
            while (ops.Count > 0)
            {
                number.Push(ApplyOp(ops.Pop(), number.Pop(), number.Pop()));
            }
            return number.Pop();
        }
        private static int Priority(char op)
        {
            if (op == '+' || op == '-') return 1;
            if (op == '*' || op == '/') return 2;
            return 0;
        }
        private static double ApplyOp(char op, double b, double a)
        {
            switch (op)
            {
                case '+': return a + b;
                case '-': return a - b;
                case '*': return a * b;
                case '/': return b == 0 ? double.NaN : a / b;
            }
            return 0;
        }
        private void btn_docfile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string url = ofd.FileName;
                    string[] lines = File.ReadAllLines(url);
                    List<string> output = new List<string>();
                    foreach (string line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        double result = Calculate(line);
                        output.Add(line + " = " + result.ToString());
                    }
                    string resultstr = "";
                    foreach (string o in output)
                    {
                        resultstr += o + "\r\n";
                    }
                    tb_result.Text = resultstr;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi đọc file: {ex.Message}", "Cảnh báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_ghifile_Click(object sender, EventArgs e)
        {
            string results = tb_result.Text;

            try
            {
                
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.FileName = "output3.txt";
                sfd.DefaultExt = "txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string url = sfd.FileName;
                    File.WriteAllText(url, tb_result.Text);
                }
                MessageBox.Show("Ghi file thành công", " ", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi ghi file: {ex.Message}", "Cảnh báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
