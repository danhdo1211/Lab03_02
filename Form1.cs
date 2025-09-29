using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace Lab03_02
{
    public partial class Form1 : Form
    {
        string filePath = ""; 

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
          
            foreach (FontFamily font in new InstalledFontCollection().Families)
            {
                cmbFonts.Items.Add(font.Name);
            }

          
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int s in sizes)
                cmbSize.Items.Add(s);

        
            cmbFonts.SelectedItem = "Tahoma";
            cmbSize.SelectedItem = 14;
            richTextBox1.Font = new Font("Tahoma", 14);
        }
        private void menuNew_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            cmbFonts.SelectedItem = "Tahoma";
            cmbSize.SelectedItem = 14;
            richTextBox1.Font = new Font("Tahoma", 14);
            filePath = "";
        }
        private void menuOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Rich Text (*.rtf)|*.rtf|Text Files (*.txt)|*.txt";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                filePath = ofd.FileName;
                if (Path.GetExtension(filePath) == ".rtf")
                    richTextBox1.LoadFile(filePath);
                else
                    richTextBox1.Text = File.ReadAllText(filePath);
            }
        }
        private void menuSave_Click(object sender, EventArgs e)
        {
            if (filePath == "")
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Rich Text (*.rtf)|*.rtf";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    filePath = sfd.FileName;
                    richTextBox1.SaveFile(filePath);
                    MessageBox.Show("Lưu thành công!");
                }
            }
            else
            {
                richTextBox1.SaveFile(filePath);
                MessageBox.Show("Đã lưu văn bản!");
            }
        }
        private void menuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void menuFormat_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;

            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richTextBox1.SelectionFont = fontDlg.Font;
                richTextBox1.SelectionColor = fontDlg.Color;
            }
        }
        private void btnBold_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Bold);
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Italic);
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Underline);
        }

        private void ToggleFontStyle(FontStyle style)
        {
            if (richTextBox1.SelectionFont != null)
            {
                Font currentFont = richTextBox1.SelectionFont;
                FontStyle newStyle;

                if (currentFont.Style.HasFlag(style))
                    newStyle = currentFont.Style & ~style;
                else
                    newStyle = currentFont.Style | style;

                richTextBox1.SelectionFont = new Font(currentFont, newStyle);
            }
        }
        private void cmbFonts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFonts.SelectedItem != null)
            {
                richTextBox1.SelectionFont = new Font(cmbFonts.SelectedItem.ToString(),
                    richTextBox1.SelectionFont.Size, richTextBox1.SelectionFont.Style);
            }
        }
        private void cmbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSize.SelectedItem != null)
            {
                float newSize = float.Parse(cmbSize.SelectedItem.ToString());
                richTextBox1.SelectionFont = new Font(richTextBox1.SelectionFont.FontFamily,
                    newSize, richTextBox1.SelectionFont.Style);
            }
        }

     
    }
}
