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

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        private string currentFile = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;
            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richText.ForeColor = fontDlg.Color;
                richText.Font = fontDlg.Font;
            }
        }

        private void loadFont()
        {
            foreach (FontFamily fontFamily in new InstalledFontCollection().Families)
            {
                cbxFont.Items.Add(fontFamily.Name);
            }
            cbxFont.SelectedItem = "Tahoma";
        }

        private void loadSize()
        {
            int[] sizeValues = new int[] { 8, 9, 10, 11, 12, 14, 16, 20, 22, 24, 26, 28, 36, 48, 72 };

            cbxSize.ComboBox.DataSource = sizeValues;
            cbxSize.SelectedItem = 14;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            loadFont();
            loadSize();
            richText.Font = new Font("Tahoma", 14, FontStyle.Regular);
        }

        private void tạoMớiVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richText.Clear();
            richText.Font = new Font("Tahoma", 14);
        }

        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Text Files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string fileExtension = System.IO.Path.GetExtension(openFileDialog.FileName).ToLower();

                    if (fileExtension == ".txt")
                    {
                        using (System.IO.StreamReader sr = new System.IO.StreamReader(openFileDialog.FileName, System.Text.Encoding.UTF8))
                        {
                            richText.Text = sr.ReadToEnd();
                        }
                    }
                    else if (fileExtension == ".rtf")
                    {
                        using (System.IO.StreamReader sr = new System.IO.StreamReader(openFileDialog.FileName, System.Text.Encoding.UTF8))
                        {
                            richText.Text = sr.ReadToEnd();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Định dạng tệp không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            richText.Clear();
            richText.Font = new Font("Tahoma", 14);
        }

        private void lưuNộiDungVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFile))
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Rich Text Format (*.rtf)|*.rtf";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    richText.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                    currentFile = sfd.FileName;
                }
            }
            else
            {
                richText.SaveFile(currentFile, RichTextBoxStreamType.RichText);
                MessageBox.Show("Lưu thành công!", "Thông báo");
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (richText.SelectionFont != null)
            {
                FontStyle style = richText.SelectionFont.Style;
                if (richText.SelectionFont.Bold)
                {
                    style &= ~FontStyle.Bold;
                }
                else
                {
                    style |= FontStyle.Bold;
                }
                richText.SelectionFont = new Font(richText.SelectionFont, style);
            }
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            if (richText.SelectionFont != null)
            {
                FontStyle style = richText.SelectionFont.Style;
                if (richText.SelectionFont.Bold)
                {
                    style &= ~FontStyle.Italic;
                }
                else
                {
                    style |= FontStyle.Italic;
                }
                richText.SelectionFont = new Font(richText.SelectionFont, style);
            }
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            if (richText.SelectionFont != null)
            {
                FontStyle style = richText.SelectionFont.Style;
                if (richText.SelectionFont.Bold)
                {
                    style &= ~FontStyle.Underline;
                }
                else
                {
                    style |= FontStyle.Underline;
                }
                richText.SelectionFont = new Font(richText.SelectionFont, style);
            }
        }

        private void cbxFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxFont.SelectedItem != null)
            {
                string fontName = cbxFont.SelectedItem.ToString();
                float size = richText.SelectionFont.Size;
                richText.SelectionFont = new Font(fontName, size);
            }
        }

        private void cbxSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxSize.SelectedItem != null)
            {
                string fontName = richText.SelectionFont.FontFamily.Name;
                float size = float.Parse(cbxSize.SelectedItem.ToString());
                richText.SelectionFont = new Font(fontName, size);
            }
        }
    }
}
