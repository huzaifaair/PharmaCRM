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
                    showAllDasquery = "SELECT P.DASId, DP.CreatedBy AS ProjectCreatedBy, P.CreatedOn AS ProjectCreatedOn, P.Honorarium, P.TitleofAccount, V.Amount AS VendorAmount, V.Vendorname " +
                                       "FROM DAS_DD_DASProject AS P LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId LEFT JOIN DAS_DD_DASVendorQuotation AS V ON V.DASId = P.DASId;";
                }
                else if (enType == (int)enUnderApprovalProcess.quotation)
                {
                    showAllDasquery = " SELECT P.DASId, DP.CreatedBy AS ProjectCreatedBy, P.CreatedOn AS ProjectCreatedOn, P.Honorarium, P.TitleofAccount, V.Amount AS VendorAmount, V.Vendorname " +
                                        "FROM DAS_DD_DASProject AS P LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId LEFT JOIN DAS_DD_DASVendorQuotation AS V ON V.DASId = P.DASId " +
                                        "AND P.ProjectStatusId IN(1,2,4,5,6,7); ";
                }
                else if (enType == (int)enUnderApprovalProcess.finalApprovedBy)
                {
                    showAllDasquery = "select * from DAS_DD_DASProject JOIN DAS_DD_Project on DAS_DD_Project.ProjectId = DAS_DD_DASProject.ProjectId where DAS_DD_DASProject.ProjectStatusId = 3";
                }
                else if (enType == (int)enUnderApprovalProcess.showAllApproved)
                {
                    showAllDasquery = "select * from DAS_DD_DASProject JOIN DAS_DD_Project on DAS_DD_Project.ProjectId = DAS_DD_DASProject.ProjectId where DAS_DD_DASProject.ProjectStatusId != 1 ";
                }

                using (SqlCommand cmd = new SqlCommand(showAllDasquery, con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            vendorQuotationUnderApproval quotationData = new vendorQuotationUnderApproval();
                            quotationData.DASID = Convert.ToInt32(reader["DASId"]);
                            quotationData.DASCreatedBy = reader["ProjectCreatedBy"] == DBNull.Value ? "" : reader["ProjectCreatedBy"].ToString();
                            quotationData.DASCreatedOn = reader["ProjectCreatedOn"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["ProjectCreatedOn"]);
                            quotationData.HonorariumAmount = Convert.ToDecimal(reader["Honorarium"]);
                            quotationData.Cheque = reader["TitleofAccount"] == DBNull.Value ? "" : reader["TitleofAccount"].ToString();
                            quotationData.PreferredVendor = reader["Vendorname"] == DBNull.Value ? "" : reader["Vendorname"].ToString();
                            quotationData.LowestPrice = reader["VendorAmount"] == DBNull.Value ? 0: Convert.ToDecimal(reader["VendorAmount"]);

                            vendorQuotation.Add(quotationData);
                        }

                    }
                }
            }
            return vendorQuotation;
        }
        public List<vendorQuotation> CreateVendorQuotation(List<vendorQuotation> vendorData)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string insertQuery = "INSERT INTO DAS_DD_DASVendorQuotation (Vendorname, Amount, FilePath, IsRecommended, DASId) " +
                                 "VALUES (@Vendorname, @Amount, @FilePath, @IsRecommended, @DASId);";

            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Images");
            Directory.CreateDirectory(uploadsFolder);

            List<vendorQuotation> insertedVendorQuotations = new List<vendorQuotation>();

            foreach (var item in vendorData)
            {
                //string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(item.Attacthments.FileName);
                //string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                
                //using (var fileStream = new FileStream(filePath, FileMode.Create))
                //{
                //    item.Attacthments.CopyTo(fileStream);
                //}

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(insertQuery, con);
                    cmd.Parameters.AddWithValue("@Vendorname", item.VendorName);
                    cmd.Parameters.AddWithValue("@Amount", item.Quotation);
                    cmd.Parameters.AddWithValue("@FilePath", item.Attacthments);
                    cmd.Parameters.AddWithValue("@IsRecommended", item.IsRecommended);
                    cmd.Parameters.AddWithValue("@DASId", item.DAS_ID);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        insertedVendorQuotations.Add(item);
                    }
                }
            }
            return insertedVendorQuotations;
        }



        public vendorQuotation UpdateVendorQuotation(int Id, vendorQuotation vendorData, IFormFile file)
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
                                     "SET Vendorname = @Vendorname, Amount = @Amount, IsRecommended = @IsRecommended, FilePath = @NewFilePath " +
                                     "WHERE Id = @Id";
                SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                updateCmd.Parameters.AddWithValue("@Vendorname", vendorData.VendorName);
                updateCmd.Parameters.AddWithValue("@Amount", vendorData.Quotation);
                updateCmd.Parameters.AddWithValue("@IsRecommended", vendorData.IsRecommended);
                updateCmd.Parameters.AddWithValue("@NewFilePath", vendorData.Attacthments);
                updateCmd.Parameters.AddWithValue("@Id", Id);
                updateCmd.ExecuteNonQuery();
            }

            //if (file != null && file.Length > 0)
            //{
            //    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
            //    if (!Directory.Exists(uploadsFolder))
            //    {
            //        Directory.CreateDirectory(uploadsFolder);
            //    }
            //    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
            //    string newFilePath = Path.Combine(uploadsFolder, uniqueFileName);
            //    using (var fileStream = new FileStream(newFilePath, FileMode.Create))
            //    {
            //        file.CopyTo(fileStream);
            //    }

      
            //    if (File.Exists(currentFilePath))
            //    {
            //        File.Delete(currentFilePath); 
            //    }
            //}           

            return vendorData;
        }

        public int DeleteVendorQuotation(int? Id)
        {
            int IsDeleted = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "delete from DAS_DD_DASVendorQuotation where Id = @Id";
                SqlCommand cmd = new SqlCommand(_sp, con);
                
                con.Open();
                cmd.Parameters.AddWithValue("@Id", Id);

                IsDeleted = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return IsDeleted;
        }

        public VendorQuotation GetVendorQuotationByDasId(int? Id)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            VendorQuotation vendor = new VendorQuotation();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM DAS_DD_DASVendorQuotation where DASId =@DASId ";

                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@DASId", Id);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    vendor.Id = Convert.ToInt32(reader["Id"]);
                    vendor.VenderName = reader["Vendorname"] == DBNull.Value ? "" : reader["Vendorname"].ToString();
                    vendor.QuotationRPs = reader["Amount"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["Amount"]);
                    vendor.Attacthments = reader["FilePath"] == DBNull.Value ? "" : reader["FilePath"].ToString();
                    vendor.IsRecommended = reader["IsRecommended"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsRecommended"]);
                    vendor.DasId = Convert.ToInt32(reader["DASId"]);
                }

            }
            return vendor;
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


    public class vendorQuotation
    {
        public int Id { get; set; }
        public int DAS_ID { get; set; }
        public string VendorName { get; set; }
        public decimal Quotation { get; set; }
        public IFormFile? Attacthments { get; set; } 
        public bool IsRecommended { get; set; }
    }

    public class VendorQuotation
    {
        public int Id { get; set; }
        public string VenderName { get; set; }
        public decimal QuotationRPs { get; set; }
        public string Attacthments { get; set; }
        public bool IsRecommended { get; set; }
        public int DasId { get; set; }
    }

    public class vendorQuotationUnderApproval
    {
        public int DASID { get; set; }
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
    }


}
