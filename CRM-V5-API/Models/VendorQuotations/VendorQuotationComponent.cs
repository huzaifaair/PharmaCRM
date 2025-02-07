using CRM_V5_API.Controllers.ConsentForm;
using CRM_V5_API.Controllers.DAS;
using CRM_V5_API.Controllers.VendorQuotations;
using CRM_V5_API.Helper;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Models.Project;
using Newtonsoft.Json.Linq;
using Npgsql;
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

        public async Task<List<vendorQuotationUnderApproval>> ShowAllDASAsync(int enType, string EmpRole, int EmpId, string teamId = "")
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<vendorQuotationUnderApproval> vendorQuotation = new List<vendorQuotationUnderApproval>();

            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    await con.OpenAsync();

                    string showAllDasquery = string.Empty;
                    if (enType == (int)enUnderApprovalProcess.showAll)
                    {
                        showAllDasquery = "CALL DD_SP_DoctorChequeUnderApproval_ShowAll(:TeamId)";
                    }
                    else if (enType == (int)enUnderApprovalProcess.quotation)
                    {
                        showAllDasquery = "CALL DD_SP_DoctorChequeUnderApproval(:TeamId)";
                    }
                    else if (enType == (int)enUnderApprovalProcess.finalApprovedBy)
                    {
                        showAllDasquery = "CALL DD_SP_DoctorChequeRequestForCheque(:TeamId)";
                    }
                    else if (enType == (int)enUnderApprovalProcess.showAllApproved)
                    {
                        showAllDasquery = "CALL DD_SP_showAllApproved(:TeamId)";
                    }
                    else if (enType == (int)enUnderApprovalProcess.showRequestedAccountTitle)
                    {
                        //var consentPolicy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ConsentFormPolicy);
                        //JObject settingsObject = JObject.Parse(consentPolicy.Settings);

                        //string employeeType1 = settingsObject["Acknowledgment"]["EmployeeType1"].ToString();
                        //string employeeValue1 = settingsObject["Acknowledgment"]["EmployeeValue1"].ToString();
                        //string employeeType2 = settingsObject["Acknowledgment"]["EmployeeType2"].ToString();
                        //string employeeValue2 = settingsObject["Acknowledgment"]["EmployeeValue2"].ToString();

                        //if (employeeType1 == "Name" || employeeType2 == "Name")
                        //{
                        //     IsAllowToExecuteQuery = CheckEmployeeCondition(employeeType1 , employeeValue1 , EmpId.ToString(), EmpRole);
                        //    if (!IsAllowToExecuteQuery)
                        //    {
                        //        IsAllowToExecuteQuery = CheckEmployeeCondition(employeeType2, employeeValue2, EmpId.ToString(), EmpRole);
                        //    }
                        //}

                        showAllDasquery = "CALL DD_SP_ShowAllRequestedAccTitle(:TeamId)";
                    }

                    using (NpgsqlCommand cmd = new NpgsqlCommand(showAllDasquery, con))
                    {
                        cmd.CommandType = CommandType.Text;

                        if (!string.IsNullOrEmpty(teamId))
                        {
                            cmd.Parameters.AddWithValue("TeamId", teamId);
                        }

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vendorQuotationUnderApproval quotationData = new vendorQuotationUnderApproval
                                {
                                    DASID = reader.IsDBNull(reader.GetOrdinal("DASId")) ? 0 : reader.GetInt32(reader.GetOrdinal("DASId")),
                                    DasCode = reader.IsDBNull(reader.GetOrdinal("DASCode")) ? string.Empty : reader.GetString(reader.GetOrdinal("DASCode")),
                                    DASCreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy")) ? string.Empty : reader.GetString(reader.GetOrdinal("CreatedBy")),
                                    DASCreatedOnFormatted = reader.IsDBNull(reader.GetOrdinal("CreatedOn")) ? "-" : DateHelper.FormatDate(reader.GetDateTime(reader.GetOrdinal("CreatedOn"))),
                                    FinalApprovalOnFormatted = reader.IsDBNull(reader.GetOrdinal("DataEntryDateTime")) ? "-" : DateHelper.FormatDate(reader.GetDateTime(reader.GetOrdinal("DataEntryDateTime"))),
                                    FinalApprovalBy = reader.IsDBNull(reader.GetOrdinal("FinalApprovalBy")) ? string.Empty : reader.GetString(reader.GetOrdinal("FinalApprovalBy")),
                                    HonorariumAmount = reader.IsDBNull(reader.GetOrdinal("Honorarium")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Honorarium")),
                                    Cheque = reader.IsDBNull(reader.GetOrdinal("TitleofAccount")) ? string.Empty : reader.GetString(reader.GetOrdinal("TitleofAccount")),
                                    PreferredVendor = reader.IsDBNull(reader.GetOrdinal("Vendorname")) ? string.Empty : reader.GetString(reader.GetOrdinal("Vendorname")),
                                    LowestPrice = reader.IsDBNull(reader.GetOrdinal("Amount")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Amount")),
                                    RecommendedQuotation = reader.IsDBNull(reader.GetOrdinal("RecommendedAmount")) ? 0 : reader.GetDecimal(reader.GetOrdinal("RecommendedAmount")),
                                    ChequeNameLastEditedOn = reader.IsDBNull(reader.GetOrdinal("checquedUpdatedOn")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("checquedUpdatedOn")),
                                    ChequeNameLastEditBy = reader.IsDBNull(reader.GetOrdinal("checquedUpdatedBy")) ? string.Empty : reader.GetString(reader.GetOrdinal("checquedUpdatedBy")),
                                    QuotationLastModifiedBy = reader.IsDBNull(reader.GetOrdinal("LastSavedBy")) ? string.Empty : reader.GetString(reader.GetOrdinal("LastSavedBy")),
                                    QuotationLastModifiedOnFormatted = reader.IsDBNull(reader.GetOrdinal("LastSavedOn")) ? "-" : DateHelper.FormatDate(reader.GetDateTime(reader.GetOrdinal("LastSavedOn")))
                                };

                                vendorQuotation.Add(quotationData);
                            }
                        }
                    }
                }

                return vendorQuotation;
            }
            catch (Exception ex)
            {
                return new List<vendorQuotationUnderApproval>();
            }
        }
        public string GetEmpNameFromID(int EmpId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string EmpName = string.Empty;
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                string selectQuery = "SELECT Name FROM VEmployeeALL WHERE EmpId = @Id";
                NpgsqlCommand selectCmd = new NpgsqlCommand(selectQuery, con);
                selectCmd.Parameters.AddWithValue("@Id", EmpId);
                EmpName = (string)selectCmd.ExecuteScalar();
            }
            return EmpName;
        }

        public bool CheckEmployeeCondition(string employeeType, string employeeValue, string EmpName , string Emprole)
		{
			if (employeeType == "Name" && employeeValue.Equals(EmpName))
			{
				return true; // Name matches
			}
			else if (employeeType == "Role" && employeeValue.Equals(Emprole))
			{
				return true; // Role matches
			}
			return false; // No match
		}
        public List<VendorQuotation> CreateVendorQuotation(List<VendorQuotation> vendorData)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string insertQuery = "INSERT INTO DAS_DD_DASVendorQuotation (Vendorname, Amount, FilePath, IsRecommended, LastSavedBy, LastSavedOn, DASId) " +
                                 "VALUES (@Vendorname, @Amount, @FilePath, @IsRecommended, @LastSavedBy, @LastSavedOn, @DASId);";
            List<VendorQuotation> insertedVendorQuotations = new List<VendorQuotation>();
            DateTime LocalDate = DateTime.Now.ToLocalTime();
            if (vendorData != null && vendorData.Count > 0)
            {
                DeleteVendorQuotationByDasId(vendorData[0].DasId);

                foreach (var item in vendorData)
                {
                    var file = FileHelper.SaveImageWeb(item.Attacthments);

                    using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                    {
                        con.Open();
                        NpgsqlCommand cmd = new NpgsqlCommand(insertQuery, con);
                        cmd.Parameters.AddWithValue("@Vendorname", item.VenderName);
                        cmd.Parameters.AddWithValue("@Amount", item.QuotationRPs);
                        cmd.Parameters.AddWithValue("@FilePath", file);
                        cmd.Parameters.AddWithValue("@IsRecommended", item.IsRecommended);
                        cmd.Parameters.AddWithValue("@LastSavedBy", item.LastSavedBy);
                        cmd.Parameters.AddWithValue("@LastSavedOn", LocalDate);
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
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                string selectQuery = "SELECT FilePath FROM DAS_DD_DASVendorQuotation WHERE Id = @Id";
                NpgsqlCommand selectCmd = new NpgsqlCommand(selectQuery, con);
                selectCmd.Parameters.AddWithValue("@Id", Id);
                currentFilePath = (string)selectCmd.ExecuteScalar();
            }

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                string updateQuery = "UPDATE DAS_DD_DASVendorQuotation " +
                                     "SET Vendorname = @Vendorname, Amount = @Amount, IsRecommended = @IsRecommended, FilePath = @NewFilePath, LastSavedBy = @LastSavedBy, LastSavedOn = @LastSavedOn " +
                                     "WHERE Id = @Id";

                var file = FileHelper.SaveImageWeb(vendorData.Attacthments);

                NpgsqlCommand updateCmd = new NpgsqlCommand(updateQuery, con);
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
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string _sp = "DELETE FROM DAS_DD_DASVendorQuotation WHERE DASId = @DASId";
                NpgsqlCommand cmd = new NpgsqlCommand(_sp, con);

                con.Open();
                cmd.Parameters.AddWithValue("@DASId", Id);

                rowsAffected = cmd.ExecuteNonQuery();
            }
            return rowsAffected;
        }

        public int DeleteVendorQuotationByDasId(int? DasId)
        {
            int rowsAffected = 0;
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string _sp = "DELETE FROM DAS_DD_DASVendorQuotation WHERE DASId = @DasId";
                NpgsqlCommand cmd = new NpgsqlCommand(_sp, con);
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
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string query = "SELECT * FROM DAS_DD_DASVendorQuotation WHERE DASId = @DasId";
                NpgsqlCommand cmd = new NpgsqlCommand(query, con);
                cmd.Parameters.AddWithValue("@DasId", dasId);

                con.Open();
                NpgsqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    VendorQuotation vendor = new VendorQuotation();
                    vendor.Id = reader.IsDBNull(reader.GetOrdinal("Id")) ? 0 : reader.GetInt32(reader.GetOrdinal("Id"));
                    vendor.VenderName = reader.IsDBNull(reader.GetOrdinal("Vendorname")) ? string.Empty : reader.GetString(reader.GetOrdinal("Vendorname"));
                    vendor.QuotationRPs = reader.IsDBNull(reader.GetOrdinal("Amount")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Amount"));
                    vendor.Attacthments = reader.IsDBNull(reader.GetOrdinal("FilePath")) ? string.Empty : reader.GetString(reader.GetOrdinal("FilePath"));
                    vendor.IsRecommended = reader.IsDBNull(reader.GetOrdinal("IsRecommended")) ? false : reader.GetBoolean(reader.GetOrdinal("IsRecommended"));
                    vendor.DasId = reader.IsDBNull(reader.GetOrdinal("DASId")) ? 0 : reader.GetInt32(reader.GetOrdinal("DASId"));

                    vendor.fileUrl = vendor.Attacthments;
                    if (!string.IsNullOrEmpty(vendor.fileUrl))
                    {
                        if (vendor.fileUrl.Contains("wwwroot"))
                        {
                            int index = vendor.fileUrl.IndexOf("wwwroot") + "wwwroot".Length;
                            vendor.fileUrl = vendor.fileUrl.Substring(index);
                        }
                        else
                        {
                            if (vendor.fileUrl.Length > 2 && vendor.fileUrl[1] == ':')
                            {
                                vendor.fileUrl = vendor.fileUrl.Substring(2);
                            }
                        }

                        vendor.fileUrl = vendor.fileUrl.Replace("\\", "/");
                    }
                    vendor.fileUrl = baseUrl + vendor.fileUrl;

                    vendorQuotations.Add(vendor);
                }
            }
            return vendorQuotations;
        }

        public List<VendorQuotation> GetVendorQuotationsByDasId(int? dasId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<VendorQuotation> vendorQuotations = new List<VendorQuotation>();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string query = "SELECT * FROM DAS_DD_DASVendorQuotation WHERE DASId = @DasId";
                NpgsqlCommand cmd = new NpgsqlCommand(query, con);
                cmd.Parameters.AddWithValue("@DasId", dasId);

                con.Open();
                NpgsqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    VendorQuotation vendor = new VendorQuotation();
                    vendor.Id = reader.IsDBNull(reader.GetOrdinal("Id")) ? 0 : reader.GetInt32(reader.GetOrdinal("Id"));
                    vendor.VenderName = reader.IsDBNull(reader.GetOrdinal("Vendorname")) ? string.Empty : reader.GetString(reader.GetOrdinal("Vendorname"));
                    vendor.QuotationRPs = reader.IsDBNull(reader.GetOrdinal("Amount")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Amount"));
                    vendor.Attacthments = reader.IsDBNull(reader.GetOrdinal("FilePath")) ? string.Empty : reader.GetString(reader.GetOrdinal("FilePath"));
                    vendor.IsRecommended = reader.IsDBNull(reader.GetOrdinal("IsRecommended")) ? false : reader.GetBoolean(reader.GetOrdinal("IsRecommended"));
                    vendor.DasId = reader.IsDBNull(reader.GetOrdinal("DASId")) ? 0 : reader.GetInt32(reader.GetOrdinal("DASId"));

                    vendorQuotations.Add(vendor);
                }

                foreach (var vendor in vendorQuotations)
                {
                    if (!string.IsNullOrEmpty(vendor.Attacthments))
                    {
                        vendor.Attacthments = FileHelper.ImageToBase64vendorQuotation(vendor.Attacthments);
                    }
                }
            }
            return vendorQuotations;
        }

        public VendorQuotation UpdateAccountTile(int? Id, string AccountTitle, string updatedBy)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            VendorQuotation vendor = new VendorQuotation();
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string query = "UPDATE DAS_DD_DASProject SET TitleofAccount = @TitleofAccount, UpdatedBy = @UpdatedBy, UpdatedOn= @UpdatedOn , IsRequestChangeTitleAcc = 0 WHERE DASId = @DASId";

                con.Open();
                NpgsqlCommand cmd = new NpgsqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TitleofAccount", AccountTitle);
                cmd.Parameters.AddWithValue("@UpdatedBy", updatedBy);
                cmd.Parameters.AddWithValue("@UpdatedOn", DateTime.Now);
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
        public DateTime? ChequeNameLastEditedOn { get; set; }
        public string DASCreatedOnFormatted { get; set; }
        public string FinalApprovalOnFormatted { get; set; }
        public string QuotationLastModifiedOnFormatted { get; set; }
    }
    public class UpdateChequeRequestModel
    {
        public int Id { get; set; }
        public string AccountTitle { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedOn { get; set; }
    }

}
