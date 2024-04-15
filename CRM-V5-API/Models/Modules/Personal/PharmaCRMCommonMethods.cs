using Microsoft.AspNetCore.Http;
using Azure.Storage.Blobs;
using Newtonsoft.Json;
using StackExchange.Redis;
using SoftronicServices;
using System.Threading;
using StackExchange.Redis.Extensions.Core.Implementations;
using StackExchange.Redis.Extensions.Core.Abstractions;
using System.Configuration;
using System.Data;
using Azure.Core;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json.Linq;
using System.Data.SqlClient;
using System.Net;
using CRM_V5_API.Models.Security;


namespace CRM_V5_API.Models.Modules.Personal
{
    public class PharmaCRMCommonMethods
    {
        public readonly IConfiguration _configuration;

        public PharmaCRMCommonMethods(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        public string GetAttachmentFileNameWithPath(string filename, string Companyid, string FormID)
        {
            string result = "";

            string chkDotinExt = string.Empty;
            string strIsCloudDeployment = _configuration["CorsSettings:IsCloudDeployment"].ToString().ToLower();
            string strFileName = Path.GetFileNameWithoutExtension(filename);
            string strFileExt = !string.IsNullOrEmpty(Path.GetExtension(filename)) ? Path.GetExtension(filename) : ".jpg";
            Utilities Utilities = new Utilities(_configuration);

            if (strFileExt[0].Equals('.'))
                chkDotinExt = strFileExt.ToLower().Substring(1);

            bool VideoExists = FormatNames.GetAllVideoFormats().Any(a => a.Equals(chkDotinExt));
            bool ImgExists = FormatNames.GetAllImgFormats().Any(a => a.Equals(chkDotinExt));
            bool DocExists = FormatNames.GetAllDocFormats().Any(a => a.Equals(chkDotinExt));

            if (!strFileExt[0].Equals('.'))
                strFileExt = "." + strFileExt;

            ContentType contentType = VideoExists ?  ContentType.Video : ImgExists ? ContentType.Image : ContentType.Document;

            int FileType = contentType == ContentType.Video ? 2 : contentType == ContentType.Image ? 1 : 3;

            if (strIsCloudDeployment.ToString().Trim() == "yes")
            {
                if (!string.IsNullOrEmpty(filename) && filename != "")
                {
                    result = Utilities.GetPath(Companyid.ToString(), Utilities.GetApplicationId(), FormID, FileType, true) + filename + Utilities.GetBlobSasUri(Utilities.GetPath(Companyid.ToString(), Utilities.GetApplicationId(), FormID, 3, false) + filename);
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(filename) && filename != "")
                {
                    result = Utilities.GetPath(Companyid.ToString(), Utilities.GetApplicationId(), FormID, FileType, false) + filename;
                }
            }

            return result;
        }


        #region Enums

        public enum ContentType
        {
            Image,
            Video,
            Document
        }

        #endregion




        #region FormatNames
        public class FormatNames
        {
            #region Video Formats

            public const string MP4 = "mp4";
            public const string AVI = "avi";
            public const string GP3 = "3gp";
            public const string MKV = "mkv";

            #endregion

            #region Images Formats

            public const string JPG = "jpg";
            public const string JPEG = "jpeg";
            public const string PNG = "png";
            public const string BMP = "bmp";
            public const string GIF = "gif";

            #endregion

            #region Document Formats

            public const string DOC = "doc";
            public const string DOCx = "docx";
            public const string XLS = "xls";
            public const string XlSx = "xlsx";
            public const string PPT = "ppt";
            public const string PPTx = "pptx";
            public const string PDF = "pdf";

            #endregion

            public FormatNames() { }

            public static List<string> GetAllVideoFormats()
            {
                List<string> VideoFormats = new List<string>();
                VideoFormats.AddRange(new List<string>() { MP4, AVI, GP3, MKV });
                return VideoFormats;
            }
            public static List<string> GetAllDocFormats()
            {
                List<string> DocFormats = new List<string>();
                DocFormats.AddRange(new List<string>() { DOC, DOCx, XLS, XlSx, PPT, PPTx, PDF });
                return DocFormats;
            }
            public static List<string> GetAllImgFormats()
            {
                List<string> ImgFormats = new List<string>();
                ImgFormats.AddRange(new List<string>() { JPG, JPEG, PNG, BMP, GIF });
                return ImgFormats;
            }
        }
        #endregion


    }
}
