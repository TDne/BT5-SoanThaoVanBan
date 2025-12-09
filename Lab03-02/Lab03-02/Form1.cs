using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadFonts();
            LoadFontSizes();
        }

        private void LoadFonts()
        {
            // Load all available fonts into the ComboBox
            InstalledFontCollection installedFonts = new InstalledFontCollection();
            foreach (FontFamily font in installedFonts.Families)
            {
                cmbFontName.Items.Add(font.Name);
            }
            
            // Set default font to Tahoma, Size 14
            cmbFontName.SelectedItem = "Tahoma";
            richTextBox1.Font = new Font("Tahoma", 14);
        }

        private void LoadFontSizes()
        {
            // Load standard font sizes
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int size in sizes)
            {
                cmbFontSize.Items.Add(size);
            }
            cmbFontSize.SelectedItem = 14;
        }

        private void cmbFontName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFontName.SelectedItem != null && richTextBox1.SelectionLength == 0)
            {
                string fontName = cmbFontName.SelectedItem.ToString();
                float fontSize = richTextBox1.Font.Size;
                richTextBox1.Font = new Font(fontName, fontSize);
            }
            else if (richTextBox1.SelectionLength > 0)
            {
                string fontName = cmbFontName.SelectedItem.ToString();
                float fontSize = richTextBox1.SelectionFont?.Size ?? richTextBox1.Font.Size;
                richTextBox1.SelectionFont = new Font(fontName, fontSize);
            }
        }

        private void cmbFontSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFontSize.SelectedItem != null && richTextBox1.SelectionLength == 0)
            {
                float fontSize = Convert.ToSingle(cmbFontSize.SelectedItem);
                string fontName = richTextBox1.Font.Name;
                richTextBox1.Font = new Font(fontName, fontSize);
            }
            else if (richTextBox1.SelectionLength > 0)
            {
                float fontSize = Convert.ToSingle(cmbFontSize.SelectedItem);
                string fontName = richTextBox1.SelectionFont?.Name ?? richTextBox1.Font.Name;
                richTextBox1.SelectionFont = new Font(fontName, fontSize);
            }
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength > 0)
            {
                Font currentFont = richTextBox1.SelectionFont;
                if (currentFont != null)
                {
                    FontStyle newStyle = (currentFont.Bold) 
                        ? currentFont.Style & ~FontStyle.Bold 
                        : currentFont.Style | FontStyle.Bold;
                    richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
                }
            }
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength > 0)
            {
                Font currentFont = richTextBox1.SelectionFont;
                if (currentFont != null)
                {
                    FontStyle newStyle = (currentFont.Italic) 
                        ? currentFont.Style & ~FontStyle.Italic 
                        : currentFont.Style | FontStyle.Italic;
                    richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
                }
            }
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength > 0)
            {
                Font currentFont = richTextBox1.SelectionFont;
                if (currentFont != null)
                {
                    FontStyle newStyle = (currentFont.Underline) 
                        ? currentFont.Style & ~FontStyle.Underline 
                        : currentFont.Style | FontStyle.Underline;
                    richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
                }
            }
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.LoadFile(openFileDialog1.FileName);
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SaveFile(saveFileDialog1.FileName);
            }
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;
            
            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richTextBox1.ForeColor = fontDlg.Color;
                richTextBox1.Font = fontDlg.Font;
                cmbFontName.SelectedItem = fontDlg.Font.Name;
                cmbFontSize.SelectedItem = (int)fontDlg.Font.Size;
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
