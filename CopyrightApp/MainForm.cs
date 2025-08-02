using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CopyrightApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            InitializeTable();
        }

        private void InitializeTable()
        {

            filesTable.ColumnCount = 4;
            filesTable.Columns[0].Name = "File";
            filesTable.Columns[1].Name = "Width";
            filesTable.Columns[2].Name = "Height";
            filesTable.Columns[3].Name = "Test";
            filesTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image files (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png";
                openFileDialog.Multiselect = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ProcessFiles(openFileDialog.FileNames);
                }
            }
        }

        private void btnOpenDirectory_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string[] imageFiles = Directory.GetFiles(folderDialog.SelectedPath, 
                        "*.*", SearchOption.TopDirectoryOnly)
                        .Where(file => file.ToLower().EndsWith(".jpg") || 
                                      file.ToLower().EndsWith(".jpeg") ||
                                      file.ToLower().EndsWith(".png")).ToArray();
                    
                    ProcessFiles(imageFiles);
                }
            }
        }

        private void ProcessFiles(string[] filePaths)
        {
            filesTable.Rows.Clear();

            foreach (string filePath in filePaths)
            {
                try
                {
                    using (Image img = Image.FromFile(filePath))
                    {
                        string fileName = Path.GetFileName(filePath);
                        filesTable.Rows.Add(fileName, img.Width, img.Height, "(e) programme [15.28]");


                        AddCopyrightAndSave(img, filePath);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обработке файла {filePath}: {ex.Message}");
                }
            }
        }

        private void AddCopyrightAndSave(Image originalImage, string originalPath)
        {
            string outputDir = Path.Combine(Path.GetDirectoryName(originalPath), "Copyrighted");
            Directory.CreateDirectory(outputDir);

            string outputPath = Path.Combine(outputDir, Path.GetFileName(originalPath));

            using (Bitmap bitmap = new Bitmap(originalImage))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {

                Font font = new Font("Arial", 20, FontStyle.Bold);
                string copyrightText = "© " + DateTime.Now.Year + " Your Company";

                SizeF textSize = graphics.MeasureString(copyrightText, font);
                Point position = new Point(
                    bitmap.Width - (int)textSize.Width - 10,
                    bitmap.Height - (int)textSize.Height - 10);


                graphics.DrawString(copyrightText, font, Brushes.Black, 
                    position.X + 1, position.Y + 1);
                

                graphics.DrawString(copyrightText, font, Brushes.White, position);


                bitmap.Save(outputPath, originalImage.RawFormat);
            }
        }
    }
}
