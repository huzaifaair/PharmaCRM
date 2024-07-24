using CRM_V5_API.Controllers.ConsentForm;
using CRM_V5_API.Controllers.DAS;
using CRM_V5_API.Controllers.VendorQuotations;
using CRM_V5_API.Helper;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Models.Project;
using Org.BouncyCastle.Bcpg.Sig;
using Org.BouncyCastle.Ocsp;
using Pipelines.Sockets.Unofficial.Arenas;
using SoftronicServices;
using StackExchange.Redis;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Numerics;
using System.Runtime.Intrinsics.Arm;

namespace CRM_V5_API.Models.VendorQuotations
{
    public class VendorQuotationComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        private readonly string connectionString;

        public VendorQuotationComponent(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }

        public List<vendorQuotationUnderApproval> ShowAllDAS(int enType)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<vendorQuotationUnderApproval> vendorQuotation = new List<vendorQuotationUnderApproval>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string showAllDasquery = string.Empty;
                if (enType == (int)enUnderApprovalProcess.showAll)
                {
                    showAllDasquery = "SELECT P.DASId, P.DASCode, emp.Name AS CreatedBy, P.CreatedOn, trans.DataEntryDateTime, trans.EmpId, trans.EmpRole, P.Honorarium, " +
                                      "P.TitleofAccount, V.Amount, V.Vendorname, V.LastSavedBy, V.LastSavedOn " +
                                      "FROM DAS_DD_DASProject P " +
                                      "LEFT JOIN DAS_DD_Project DP ON DP.ProjectId = P.ProjectId " +
                                      "LEFT JOIN DAS_DD_DASVendorQuotation V ON V.DASId = P.DASId " +
                                      "LEFT JOIN vEmployeeAll emp ON DP.CreatedBy = emp.EmpId " +
                                      "LEFT JOIN DAS_DD_TransactionLogTAB trans ON P.DASId = trans.Code";

                }
                else if (enType == (int)enUnderApprovalProcess.quotation)
                {
                    showAllDasquery = @"SELECT P.DASId,P.DASCode,emp.Name AS CreatedBy,P.CreatedOn,trans.DataEntryDateTime,trans.EmpId,trans.EmpRole,P.Honorarium,P.TitleofAccount,V.Amount,V.Vendorname,v.LastSavedBy,v.LastSavedOn
                                        FROM DAS_DD_DASProject AS P
                                        LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
                                        LEFT JOIN DAS_DD_DASVendorQuotation AS V ON V.DASId = P.DASId
                                        LEFT JOIN vEmployeeAll AS emp ON P.CreatedBy = emp.EmpId
                                        LEFT JOIN DAS_DD_TransactionLogTAB AS trans ON P.DASId = trans.Code
                                        WHERE P.ProjectStatusId IN (1, 2, 4, 5, 6, 7) AND V.DASId IS NULL;";
                }
                else if (enType == (int)enUnderApprovalProcess.finalApprovedBy)
                {
                    showAllDasquery = "SELECT ds.DASId, emp.Name AS CreatedBy, ds.CreatedOn, trans.DataEntryDateTime, trans.EmpId, trans.EmpRole, ds.Honorarium, " +
                                      "ds.TitleofAccount, vn.Vendorname, vn.Amount, vn.LastSavedBy, vn.LastSavedOn " +
                                      "FROM DAS_DD_DASProject ds " +
                                      "LEFT JOIN DAS_DD_DASVendorQuotation vn ON ds.DASId = vn.DASId " +
                                      "LEFT JOIN DAS_DD_Project pr ON pr.ProjectId = ds.ProjectId " +
                                      "LEFT JOIN vEmployeeAll emp ON ds.CreatedBy = emp.EmpId " +
                                      "LEFT JOIN DAS_DD_TransactionLogTAB trans ON ds.DASId = trans.Code " +
                                      "WHERE ds.ProjectStatusId = 3";
                }
                else if (enType == (int)enUnderApprovalProcess.showAllApproved)
                {
                    showAllDasquery = @"SELECT ds.DASId,ds.DASCode,emp.Name AS CreatedBy,ds.CreatedOn,
                                        trans.DataEntryDateTime,trans.EmpId,trans.EmpRole,ds.Honorarium,ds.TitleofAccount,vn.Vendorname,vn.Amount,vn.LastSavedBy,vn.LastSavedOn
                                        FROM  DAS_DD_DASProject ds
                                        LEFT JOIN DAS_DD_DASVendorQuotation vn ON ds.DASId = vn.DASId
                                        LEFT JOIN DAS_DD_Project pr ON pr.ProjectId = ds.ProjectId
                                        LEFT JOIN vEmployeeAll emp ON ds.CreatedBy = emp.EmpId
                                        LEFT JOIN DAS_DD_TransactionLogTAB trans ON ds.DASId = trans.Code
                                        WHERE ds.ProjectStatusId != 1";
                }

                using (SqlCommand cmd = new SqlCommand(showAllDasquery, con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            vendorQuotationUnderApproval quotationData = new vendorQuotationUnderApproval();
                            quotationData.DASID = reader.TryGetValue<int>("DASId");
                            quotationData.DasCode = reader.TryGetValue<string>("DASCode");
                            quotationData.DASCreatedBy = reader.TryGetValue<string>("CreatedBy");

                            // Handle nullable DateTime properties
                            if (!reader.IsDBNull(reader.GetOrdinal("CreatedOn")))
                            {
                                quotationData.DASCreatedOn = reader.GetDateTime(reader.GetOrdinal("CreatedOn"));
                                quotationData.DASCreatedOnFormatted = DateHelper.FormatDate(quotationData.DASCreatedOn);
                            }
                            else
                            {                                
                                quotationData.DASCreatedOnFormatted = "-";
                            }

                            if (!reader.IsDBNull(reader.GetOrdinal("DataEntryDateTime")))
                            {
                                quotationData.FinalApprovalOn = reader.GetDateTime(reader.GetOrdinal("DataEntryDateTime"));
                                quotationData.FinalApprovalOnFormatted = DateHelper.FormatDate(quotationData.FinalApprovalOn);
                            }
                            else
                            {                                
                                quotationData.FinalApprovalOnFormatted = "-";
                            }

                            quotationData.HonorariumAmount = reader.TryGetValue<decimal>("Honorarium");
                            quotationData.Cheque = reader.TryGetValue<string>("TitleofAccount");
                            quotationData.PreferredVendor = reader.TryGetValue<string>("Vendorname");
                            quotationData.LowestPrice = reader.TryGetValue<decimal>("Amount");
                            quotationData.QuotationLastModifiedBy = reader.TryGetValue<string>("LastSavedBy");

                            // Handle nullable DateTime property
                            if (!reader.IsDBNull(reader.GetOrdinal("LastSavedOn")))
                            {
                                quotationData.QuotationLastModifiedOn = reader.GetDateTime(reader.GetOrdinal("LastSavedOn"));
                                quotationData.QuotationLastModifiedOnFormatted = DateHelper.FormatDate(quotationData.QuotationLastModifiedOn);
                            }
                            else
                            {
                                quotationData.QuotationLastModifiedOnFormatted = "-";
                            }
                            vendorQuotation.Add(quotationData);
                        }

                    }
                }
            }
            return vendorQuotation;
        }
        public List<VendorQuotation> CreateVendorQuotation(List<VendorQuotation> vendorData)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string insertQuery = "INSERT INTO DAS_DD_DASVendorQuotation (Vendorname, Amount, FilePath, IsRecommended, LastSavedBy, LastSavedOn, DASId) " +
                                 "VALUES (@Vendorname, @Amount, @FilePath, @IsRecommended, @LastSavedBy, @LastSavedOn, @DASId);";
            List<VendorQuotation> insertedVendorQuotations = new List<VendorQuotation>();

            if (vendorData != null && vendorData.Count > 0)
            {
                DeleteVendorQuotationByDasId(vendorData[0].DasId);

                foreach (var item in vendorData)
                {                   
                    var file = FileHelper.SaveImageWeb(item.Attacthments);

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand(insertQuery, con);
                        cmd.Parameters.AddWithValue("@Vendorname", item.VenderName);
                        cmd.Parameters.AddWithValue("@Amount", item.QuotationRPs);
                        cmd.Parameters.AddWithValue("@FilePath", file);
                        cmd.Parameters.AddWithValue("@IsRecommended", item.IsRecommended);
                        cmd.Parameters.AddWithValue("@LastSavedBy", item.LastSavedBy);
                        cmd.Parameters.AddWithValue("@LastSavedOn", item.LastSavedOn);
                        cmd.Parameters.AddWithValue("@DASId", item.DasId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            insertedVendorQuotations.Add(item);
                        }
                    }
                }
            }
            return insertedVendorQuotations;
        }



        public VendorQuotation UpdateVendorQuotation(int Id, VendorQuotation vendorData)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string currentFilePath;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string selectQuery = "SELECT FilePath FROM DAS_DD_DASVendorQuotation WHERE Id = @Id";
                SqlCommand selectCmd = new SqlCommand(selectQuery, con);
                selectCmd.Parameters.AddWithValue("@Id", Id);
                currentFilePath = (string)selectCmd.ExecuteScalar();
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string updateQuery = "UPDATE DAS_DD_DASVendorQuotation " +
                                     "SET Vendorname = @Vendorname, Amount = @Amount, IsRecommended = @IsRecommended, FilePath = @NewFilePath, LastSavedBy = @LastSavedBy, LastSavedOn = @LastSavedOn " +

                                     "WHERE Id = @Id";

                var file = FileHelper.SaveImage(vendorData.Attacthments);

                SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                updateCmd.Parameters.AddWithValue("@Vendorname", vendorData.VenderName);
                updateCmd.Parameters.AddWithValue("@Amount", vendorData.QuotationRPs);
                updateCmd.Parameters.AddWithValue("@IsRecommended", vendorData.IsRecommended);
                updateCmd.Parameters.AddWithValue("@NewFilePath", file);
                updateCmd.Parameters.AddWithValue("@LastSavedBy", vendorData.LastSavedBy);
                updateCmd.Parameters.AddWithValue("@LastSavedOn", DateTime.Now);

                updateCmd.Parameters.AddWithValue("@Id", Id);
                updateCmd.ExecuteNonQuery();
            }
            return vendorData;
        }

        public int DeleteVendorQuotation(int? Id)
        {
            int rowsAffected = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "DELETE FROM DAS_DD_DASVendorQuotation where DASId  = @DASId";
                SqlCommand cmd = new SqlCommand(_sp, con);

                con.Open();
                cmd.Parameters.AddWithValue("@DASId", Id);

                rowsAffected = cmd.ExecuteNonQuery();
            }
            return rowsAffected;
        }

        public int DeleteVendorQuotationByDasId(int? DasId)
        {
            int rowsAffected = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "DELETE FROM DAS_DD_DASVendorQuotation WHERE DASId = @DasId";
                SqlCommand cmd = new SqlCommand(_sp, con);
                con.Open();
                cmd.Parameters.AddWithValue("@DasId", DasId);

                rowsAffected = cmd.ExecuteNonQuery();
            }
            return rowsAffected;
        }



        public List<VendorQuotation> GetVendorQuotationsByDasIdForApp(int? dasId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<VendorQuotation> vendorQuotations = new List<VendorQuotation>();
            string baseUrl = _configuration["CorsSettings:BaseUrl"];
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM DAS_DD_DASVendorQuotation WHERE DASId = @DasId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@DasId", dasId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    VendorQuotation vendor = new VendorQuotation();
                    vendor.Id = reader.TryGetValue<int>("Id");
                    vendor.VenderName = reader.TryGetValue<string>("Vendorname");
                    vendor.QuotationRPs = reader.TryGetValue<decimal>("Amount");
                    vendor.Attacthments = reader.TryGetValue<string>("FilePath");
                    vendor.IsRecommended = reader.TryGetValue<bool>("IsRecommended");
                    vendor.DasId = reader.TryGetValue<int>("DASId");

                    vendor.fileUrl = vendor.Attacthments;
                    
                    if (!string.IsNullOrEmpty(vendor.fileUrl))
                    {
                        if (vendor.fileUrl.Length > 2 && vendor.fileUrl[1] == ':')
                        {
                            vendor.fileUrl = vendor.fileUrl.Substring(2);
                        }
                        vendor.fileUrl = vendor.fileUrl.Replace("\\", "/");
                    }
                    vendor.fileUrl = baseUrl + vendor.fileUrl;

                    vendorQuotations.Add(vendor);
                }

                //foreach (var vendor in vendorQuotations)
                //{
                //    if (!string.IsNullOrEmpty(vendor.Attacthments))
                //    {
                //        vendor.Attacthments = FileHelper.ImageToBase64ForApp(vendor.Attacthments);
                //    }
                //}
            }
            return vendorQuotations;
        }

        public List<VendorQuotation> GetVendorQuotationsByDasId(int? dasId)
        {

            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<VendorQuotation> vendorQuotations = new List<VendorQuotation>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM DAS_DD_DASVendorQuotation WHERE DASId = @DasId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@DasId", dasId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    VendorQuotation vendor = new VendorQuotation();
                    vendor.Id = reader.TryGetValue<int>("Id");
                    vendor.VenderName = reader.TryGetValue<string>("Vendorname");
                    vendor.QuotationRPs = reader.TryGetValue<decimal>("Amount");
                    vendor.Attacthments = reader.TryGetValue<string>("FilePath");
                    vendor.IsRecommended = reader.TryGetValue<bool>("IsRecommended");
                    vendor.DasId = reader.TryGetValue<int>("DASId");

                    vendorQuotations.Add(vendor);
                }

                foreach (var vendor in vendorQuotations)
                {
                    if (!string.IsNullOrEmpty(vendor.Attacthments))
                    {
                        vendor.Attacthments = FileHelper.ImageToBase64(vendor.Attacthments);
                    }
                }
            }
            return vendorQuotations;
        }





        public VendorQuotation UpdateAccountTile(int? Id, string AccountTitle)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            VendorQuotation vendor = new VendorQuotation();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE DAS_DD_DASProject SET TitleofAccount =@TitleofAccount WHERE DASId = @DASId ";

                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TitleofAccount", AccountTitle);
                cmd.Parameters.AddWithValue("@DASId", Id);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return vendor;
                }
                else
                {
                    return null;
                }

            }
        }
    }

    public class VendorQuotation
    {
        public int Id { get; set; }
        public string VenderName { get; set; }
        public decimal QuotationRPs { get; set; }
        public string Attacthments { get; set; }
        public bool IsRecommended { get; set; }
        public int DasId { get; set; }
        public string LastSavedBy { get; set; }
        public DateTime LastSavedOn { get; set; }
        public string fileUrl { get; set; }
    }

    public class vendorQuotationUnderApproval
    {
        public int DASID { get; set; }
        public string DasCode { get; set; }
        public decimal HonorariumAmount { get; set; }
        public string DASCreatedBy { get; set; }
        public DateTime DASCreatedOn { get; set; }
        public DateTime FinalApprovalOn { get; set; }
        public string FinalApprovalBy { get; set; }
        public string Cheque { get; set; }
        public decimal RecommendedQuotation { get; set; }
        public string PreferredVendor { get; set; }
        public decimal LowestPrice { get; set; }
        public DateTime QuotationLastModifiedOn { get; set; }
        public string QuotationLastModifiedBy { get; set; }
        public string ChequeNameLastEditBy { get; set; }
        public DateTime ChequeNameLastEditedOn { get; set; }
        public string DASCreatedOnFormatted { get; set; }
        public string FinalApprovalOnFormatted { get; set; }
        public string QuotationLastModifiedOnFormatted { get; set; }
    }
    public class UpdateChequeRequestModel{
        public int Id { get; set; }
        public string AccountTitle { get; set; }
    }

}
