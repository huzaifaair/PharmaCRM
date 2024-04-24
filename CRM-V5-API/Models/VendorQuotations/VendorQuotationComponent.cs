using CRM_V5_API.Models.Product;
using Pipelines.Sockets.Unofficial.Arenas;
using SoftronicServices;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;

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
                if (enType == (int)enUnderApprovalProcess.showAll || enType == (int)enUnderApprovalProcess.showAllApproved)
                {
                    showAllDasquery = "SELECT P.DASId, DP.CreatedBy AS ProjectCreatedBy, P.CreatedOn AS ProjectCreatedOn, P.Honorarium, P.TitleofAccount, V.Amount AS VendorAmount, V.Vendorname " +
                                       "FROM DAS_DD_DASProject AS P LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId LEFT JOIN DAS_DD_DASVendorQuotation AS V ON V.DASId = P.DASId;";
                }
                else if (enType == (int)enUnderApprovalProcess.quotation)
                {
                    showAllDasquery = "SELECT P.DASId, DP.CreatedBy AS ProjectCreatedBy, P.CreatedOn AS ProjectCreatedOn, P.Honorarium, P.TitleofAccount, V.Vendorname, V.Amount AS VendorAmount, " +
                                       "P.ProjectStatusId FROM DAS_DD_DASProject AS P LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId LEFT JOIN DAS_DD_DASVendorQuotation AS V ON V.DASId = P.DASId " +
                                       "WHERE P.ProjectStatusId IN (1,2,4,5,6,7) and V.Amount IS NULL OR P.TitleofAccount IS NULL";
                }
                else if (enType == (int)enUnderApprovalProcess.finalApprovedBy)
                {
                    showAllDasquery = "SELECT P.DASId, DP.CreatedBy AS ProjectCreatedBy, P.CreatedOn AS ProjectCreatedOn, P.Honorarium, P.TitleofAccount, V.Vendorname, V.Amount AS VendorAmount, " +
                                       "P.ProjectStatusId FROM DAS_DD_DASProject AS P LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId LEFT JOIN DAS_DD_DASVendorQuotation AS V ON V.DASId = P.DASId " +
                                       "WHERE P.ProjectStatusId = 3 ";
                }

                using (SqlCommand cmd = new SqlCommand(showAllDasquery, con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            vendorQuotationUnderApproval quotationData = new vendorQuotationUnderApproval();
                            quotationData.DASID = Convert.ToInt32(reader["DASId"]);
                            quotationData.DASCreatedBy = reader["ProjectCreatedBy"] == DBNull.Value ? null : reader["ProjectCreatedBy"].ToString();
                            quotationData.DASCreatedOn = reader["ProjectCreatedOn"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["ProjectCreatedOn"]);
                            quotationData.HonorariumAmount = Convert.ToDecimal(reader["Honorarium"]);
                            quotationData.Cheque = reader["TitleofAccount"] == DBNull.Value ? null : reader["TitleofAccount"].ToString();
                            quotationData.PreferredVendor = reader["Vendorname"] == DBNull.Value ? null : reader["Vendorname"].ToString();
                            quotationData.LowestPrice = reader["VendorAmount"] == DBNull.Value ? (decimal)0.0 : Convert.ToDecimal(reader["VendorAmount"]);

                            vendorQuotation.Add(quotationData);
                        }

                    }
                }
            }
            return vendorQuotation;
        }

        public vendorQuotation CreateVendorQuotation(vendorQuotation vendorData)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();

            string insertQuery = "INSERT INTO DAS_DD_DASVendorQuotation (Vendorname, Amount, FilePath, IsRecommended, DASId) " +
                                 "VALUES (@Vendorname, @Amount, @FilePath, @IsRecommended, @DASId);";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(insertQuery, con);

                cmd.Parameters.AddWithValue("@Vendorname", vendorData.VendorName);
                cmd.Parameters.AddWithValue("@Amount", vendorData.Quotation);
                cmd.Parameters.AddWithValue("@FilePath", vendorData.Attacthments);
                cmd.Parameters.AddWithValue("@IsRecommended", vendorData.IsRecommended);
                cmd.Parameters.AddWithValue("@DASId", vendorData.DAS_ID);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return vendorData;
                }
                else
                {
                    return null;
                }
            }
        }

        public vendorQuotation UpdateVendorQuotation(int Id, vendorQuotation vendorData)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();

            string updateQuery = "UPDATE DAS_DD_DASVendorQuotation SET Vendorname = @Vendorname, " +
                                  "Amount = @Amount, FilePath = @FilePath, IsRecommended = @IsRecommended " +
                                   "WHERE Id = @Id;";   

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(updateQuery, con);

                cmd.Parameters.AddWithValue("@Vendorname", vendorData.VendorName);
                cmd.Parameters.AddWithValue("@Amount", vendorData.Quotation);
                cmd.Parameters.AddWithValue("@FilePath", vendorData.Attacthments);
                cmd.Parameters.AddWithValue("@IsRecommended", vendorData.IsRecommended);
                cmd.Parameters.AddWithValue("@Id", Id);

                cmd.ExecuteNonQuery();
            }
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



    }


    public class vendorQuotation
    {
        public int Id { get; set; }
        public int DAS_ID { get; set; }
        public string VendorName { get; set; }
        public decimal Quotation { get; set; }
        public string Attacthments { get; set; }
        public bool IsRecommended { get; set; }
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
