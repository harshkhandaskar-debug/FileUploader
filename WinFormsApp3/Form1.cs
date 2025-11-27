
using Npgsql;
using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace FileUploaderApp
{
    public class Form1 : Form
    {
        TextBox txtUserId;
        Button btnUploadFile;
        Button btnUploadFolder;
        ListBox lstUploads;

        string connectionString = "Host=localhost;Username=postgres;Password=2704;Database=project";

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "File Uploader App";
            this.ClientSize = new Size(420, 420);

            txtUserId = new TextBox();
            txtUserId.Location = new Point(20, 20);
            txtUserId.Size = new Size(260, 25);
            txtUserId.PlaceholderText = "Enter User ID: ";
            this.Controls.Add(txtUserId);

            btnUploadFile = new Button();
            btnUploadFile.Text = "Upload File";
            btnUploadFile.Location = new Point(20, 60);
            btnUploadFile.Size = new Size(150, 30);
            btnUploadFile.Click += btnUploadFile_Click;
            this.Controls.Add(btnUploadFile);

            btnUploadFolder = new Button();
            btnUploadFolder.Text = "Upload Folder";
            btnUploadFolder.Location = new Point(20, 100);
            btnUploadFolder.Size = new Size(150, 30);
            btnUploadFolder.Click += btnUploadFolder_Click;
            this.Controls.Add(btnUploadFolder);

            lstUploads = new ListBox();
            lstUploads.Location = new Point(20, 150);
            lstUploads.Size = new Size(350, 200);
            this.Controls.Add(lstUploads);
        }

        private void btnUploadFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = true;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string file in dialog.FileNames)
                    SaveFile(file);
            }
        }

        private void btnUploadFolder_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folder = new FolderBrowserDialog();

            if (folder.ShowDialog() == DialogResult.OK)
            {
                foreach (string file in Directory.GetFiles(folder.SelectedPath))
                    SaveFile(file);
            }
        }

        private void SaveFile(string sourcePath)
        {
            try
            {
                string uploadsDirectory = @"C:\UploadedFiles";

                string originalFolder = new DirectoryInfo(Path.GetDirectoryName(sourcePath)).Name;

                string folderPath = Path.Combine(uploadsDirectory, originalFolder);

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fileName = Path.GetFileName(sourcePath);
                string destinationPath = Path.Combine(folderPath, fileName);

                File.Copy(sourcePath, destinationPath, true);

                SavePathToDatabase(fileName, destinationPath);

                lstUploads.Items.Add($"Saved: {fileName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void SavePathToDatabase(string fileName, string filePath)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO uploads(user_id, file_name, file_path) VALUES (@u, @f, @p)";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@u", int.Parse(txtUserId.Text));
                    cmd.Parameters.AddWithValue("@f", fileName);
                    cmd.Parameters.AddWithValue("@p", filePath);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
