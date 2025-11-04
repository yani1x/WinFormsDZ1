
using System;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;

namespace RegistrationWithPhoto
{
    public partial class Form1 : Form
    {
        private string selectedImagePath = null;
        private ImageValidator validator = new ImageValidator();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSelectPhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFile = new OpenFileDialog())
            {
                openFile.Title = "Виберіть фото";
                openFile.Filter = "Зображення (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFile.FileName;
                    string error = validator.ValidateImage(filePath);
                    if (error != null)
                    {
                        MessageBox.Show(error, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    selectedImagePath = filePath;
                    pbPhoto.Image = validator.LoadImage(filePath);
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("Введіть ім'я користувача!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (selectedImagePath == null)
            {
                MessageBox.Show("Виберіть фото перед реєстрацією!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
            Directory.CreateDirectory(imagesDir);

            string newFileName = $"{txtName.Text}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(selectedImagePath)}";
            string newFilePath = Path.Combine(imagesDir, newFileName);

            File.Copy(selectedImagePath, newFilePath, true);

            MessageBox.Show($"Користувач {txtName.Text} зареєстрований!\nФото збережено в: {newFilePath}", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
