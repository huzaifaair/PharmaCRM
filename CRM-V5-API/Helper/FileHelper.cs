using System.Text.RegularExpressions;

namespace CRM_V5_API.Helper
{
    public class FileHelper
    {

        public static string ConvertFileToBase64(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                throw new ArgumentException("File path cannot be null or empty", nameof(filePath));
            }

            if (File.Exists(filePath))
            {
                throw new FileNotFoundException("File not found", filePath);
            }

            try
            {
                byte[] fileBytes = File.ReadAllBytes(filePath);
                return Convert.ToBase64String(fileBytes);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while converting the file to Base64", ex);
            }
        }


        public static string ImageToBase64(string imagePath)
        {
            if (File.Exists(imagePath))
            {
                byte[] imageBytes = File.ReadAllBytes(imagePath);
                string fileName = imagePath.Split("\\")[8];
                fileName = fileName.Split(".")[1];

                string extention = $"data:image/{fileName};base64,";
                string base64String = Convert.ToBase64String(imageBytes);

                return extention + base64String;
            }
            else
            {
                return "";
            }

        }

        public static string ImageToBase64vendorQuotation(string imagePath)
        {
            if (File.Exists(imagePath))
            {
                byte[] imageBytes = File.ReadAllBytes(imagePath);
                string fileName = imagePath.Split("\\")[5];
                fileName = fileName.Split(".")[1];

                string extention = $"data:image/{fileName};base64,";
                string base64String = Convert.ToBase64String(imageBytes);

                return extention + base64String;
            }
            else
            {
                return "";
            }

        }

        public static string ImageToBase64ForApp(string imagePath)
        {
            if (File.Exists(imagePath))
            {
                byte[] imageBytes = File.ReadAllBytes(imagePath);
                string base64String = Convert.ToBase64String(imageBytes);

                return base64String;
            }
            else
            {
                return "";
            }
        }

        public static string SaveImage(string base64ImageData)
        {
            if (base64ImageData == null)
                return string.Empty;

            byte[] imageData = Convert.FromBase64String(base64ImageData);

            string fileName = $"{Guid.NewGuid()}.jpeg";
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileName);

            File.WriteAllBytes(filePath, imageData);
            return filePath;
        }

        public static string SaveImageWeb(string base64ImageData)
        {
            if (base64ImageData == null)
                return string.Empty;

            string mimeType = GetImageFormat(base64ImageData);
            byte[] imageData = Convert.FromBase64String(base64ImageData.Split(",")[1]);

            string fileName = $"{Guid.NewGuid()}.{mimeType}";
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileName);

            File.WriteAllBytes(filePath, imageData);
            return filePath;
        }

        static string GetImageFormat(string image)
        {
            Regex regex = new Regex(@"^data:image/([a-z]+);base64,");
            Match match = regex.Match(image);
            if (match.Success)
            {
                return match.Groups[1].Value;
            }
            else
            {
                return null;
            }
        }


    }
}
