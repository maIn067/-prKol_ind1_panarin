using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace prKol_ind1_panarin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            txtInputPath.Text = openFileDialog1.FileName;
            string outputPath = Path.Combine(Application.StartupPath, "output.txt");
            txtOutputPath.Text = outputPath;
            rtbLog.Clear();
            try
            {
                if (!File.Exists(txtInputPath.Text))
                {
                    rtbLog.AppendText($"Файл не найден: {txtInputPath.Text}\n");
                    return;
                }
                string fileCounter = File.ReadAllText(txtInputPath.Text);
                var numbers = fileCounter.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
                rtbLog.AppendText($"Прочитано чисел: {numbers.Count}\nИсходный: {string.Join(" ", numbers)}\n\n");
                Stack<string> stack = new Stack<string>();
                numbers.ForEach(n => stack.Push(n));
                string reverse = string.Join(" ", stack.Select(x => x));
                File.WriteAllText(outputPath, reverse);
                rtbLog.AppendText($"Файл создан. Путь к нему: {outputPath}\nЕго содержимое: {reverse}\n");
            }catch(Exception ex)
            {
                rtbLog.AppendText($"Ошибка: {ex.Message}");
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
