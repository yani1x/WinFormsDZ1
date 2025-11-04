using System;
using System.Drawing;
using System.IO;

namespace RegistrationWithPhoto
{
    public class ImageValidator
    {
        private readonly string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
        private const double maxFileSizeMB = 5.0;

        public string ValidateImage(string filePath)
        {
            FileInfo fileInfo = new FileInfo(filePath);
            string ext = fileInfo.Extension.ToLower();

            if (Array.IndexOf(allowedExtensions, ext) == -1)
                return "Файл не є зображенням дозволеного типу (jpg, jpeg, png).";

            double fileSizeMB = fileInfo.Length / (1024.0 * 1024.0);
            if (fileSizeMB > maxFileSizeMB)
                return "Файл занадто великий! Максимальний розмір — 5 МБ.";

            try
            {
                using (var img = Image.FromFile(filePath)) { }
            }
            catch
            {
                return "Не вдалося відкрити файл як зображення.";
            }

            return null;
        }

        public Image LoadImage(string filePath)
        {
            return Image.FromFile(filePath);
        }
    }
}
