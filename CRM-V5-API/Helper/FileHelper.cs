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
                byte[] fileBytes = File.ReadAllBytes(imagePath);

                string mimeType = GetMimeType(imagePath);// Get the MIME type based on the file extension
                string base64String = Convert.ToBase64String(fileBytes);

                // Return the base64 string prefixed with the MIME type
                return $"data:{mimeType};base64,{base64String}";

            }
            else
            {
                return "";
            }

        }
        private static string GetMimeType(string filePath)
        {
            string extension = Path.GetExtension(filePath).ToLowerInvariant();

            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".txt" => "text/plain",
                _ => throw new NotSupportedException($"Unsupported file type: {extension}")
            };
        }
        //public static string ImageToBase64vendorQuotation(string imagePath)
        //{
        //    if (File.Exists(imagePath))
        //    {
        //        byte[] imageBytes = File.ReadAllBytes(imagePath);
        //        string fileName = imagePath.Split("\\")[5];
        //        fileName = fileName.Split(".")[1];

        //        string extention = $"data:image/{fileName};base64,";
        //        string base64String = Convert.ToBase64String(imageBytes);

        //        return extention + base64String;
        //    }
        //    else
        //    {
        //        return "";
        //    }

        //}

        public static string ImageToBase64vendorQuotation(string filePath)
        {
            if (!File.Exists(filePath))
                return string.Empty;

            // Read the file as bytes
            byte[] fileBytes = File.ReadAllBytes(filePath);

            // Get the file extension and determine the MIME type
            string fileExtension = Path.GetExtension(filePath).ToLowerInvariant();
            string mimeType = fileExtension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".txt" => "text/plain",
                _ => throw new NotSupportedException($"File type {fileExtension} is not supported.")
            };

            // Convert to base64 string
            string base64String = Convert.ToBase64String(fileBytes);

            // Combine MIME type and base64 string
            return $"data:{mimeType};base64,{base64String}";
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

        //public static string SaveImageWeb(string base64ImageData)
        //{
        //    if (base64ImageData == null)
        //        return string.Empty;

        //    string mimeType = GetImageFormat(base64ImageData);
        //    byte[] imageData = Convert.FromBase64String(base64ImageData.Split(",")[1]);

        //    string fileName = $"{Guid.NewGuid()}.{mimeType}";
        //    string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileName);

        //    File.WriteAllBytes(filePath, imageData);
        //    return filePath;
        //}

        public static string SaveImageWeb(string base64ImageData)
        {
            if (string.IsNullOrWhiteSpace(base64ImageData))
                return string.Empty;

            // Extract MIME type and validate
            string mimeType = GetFileFormat(base64ImageData);
            if (string.IsNullOrWhiteSpace(mimeType))
                throw new ArgumentException("Invalid base64 image data or unsupported file type.");

            // Map MIME type to file extension
            string fileExtension = mimeType switch
            {
                "image/jpeg" => "jpg",
                "image/png" => "png",
                "image/gif" => "gif",
                "application/pdf" => "pdf",
                "application/msword" => "doc",
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document" => "docx",
                "application/vnd.ms-excel" => "xls",
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" => "xlsx",
                "text/plain" => "txt",
                _ => throw new NotSupportedException($"File type {mimeType} is not supported.")
            };

            // Decode the base64 data
            byte[] fileData;
            try
            {
                fileData = Convert.FromBase64String(base64ImageData.Split(",")[1]);
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Invalid base64 data format.", ex);
            }

            // Generate file name and path
            string fileName = $"{Guid.NewGuid()}.{fileExtension}";
            string fileDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

            // Ensure the directory exists
            if (!Directory.Exists(fileDirectory))
                Directory.CreateDirectory(fileDirectory);

            string filePath = Path.Combine(fileDirectory, fileName);

            // Save the file
            File.WriteAllBytes(filePath, fileData);

            return filePath;
        }

        static string GetFileFormat(string image)
        {
            Regex regex = new Regex(@"^data:([a-zA-Z0-9\-\/\.]+);base64,");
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
