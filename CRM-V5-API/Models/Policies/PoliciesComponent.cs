using CRM_V5_API.Controllers.DAS;
using CRM_V5_API.Helper;
using CRM_V5_API.Models.ConsentForm;
using CRM_V5_API.Models.DashboardAPIs;
using CRM_V5_API.Models.Security;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Npgsql;
using Org.BouncyCastle.Ocsp;
using Pipelines.Sockets.Unofficial.Arenas;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Reflection;
using System.Text;
using System.Text.Json;
using static CRM_V5_API.Controllers.Security.SecurityController;

namespace CRM_V5_API.Models.Policies
{
    public class PoliciesComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        private readonly string connectionString;


        public PoliciesComponent(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);

        }

        public bool DasSuccessfull(DasSuccessfullCriteria dasSuccessfullCriteria, string UserId)
        {
            try
            {
                string storedProcedureName = "DD_SP_PoliciesMasterOrDetail";
                string SettingJson = GenericListCovertToJson<DasSuccessfullCriteria>(dasSuccessfullCriteria);
                SavePolicesInDb(new string[] { "@PoliciesId", "@Settings", "@DataEntryEditUserId" }, new string[] { ((int)enDAS_DD_PoliciesMasterTAB.CriteriaForDASSuccessful).ToString(), SettingJson, UserId }, storedProcedureName);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool DasRejected(List<RejectedDas> rejectedDas, string UserId)
        {
            try
            {
                string storedProcedureName = "DD_SP_PoliciesMasterOrDetail";
                string SettingJson = GenericListCovertToJson<List<RejectedDas>>(rejectedDas);
                SavePolicesInDb(new string[] { "@PoliciesId", "@Settings", "@DataEntryEditUserId" }, new string[] { ((int)enDAS_DD_PoliciesMasterTAB.RejectedDAS).ToString(), SettingJson, UserId }, storedProcedureName);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool EscalationPolicy(EscalationPolicy escalationPolicy, string UserId)
        {
            try
            {
                string storedProcedureName = "DD_SP_PoliciesMasterOrDetail";
                string SettingJson = GenericListCovertToJson<EscalationPolicy>(escalationPolicy);
                SavePolicesInDb(new string[] { "@PoliciesId", "@Settings", "@DataEntryEditUserId" }, new string[] { ((int)enDAS_DD_PoliciesMasterTAB.EscalationPolicy).ToString(), SettingJson, UserId }, storedProcedureName);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }         
        }

        public bool ApprovalAuthority(ApprovalAuthority approvalAuthority, string UserId)
        {
            try
            {
                string storedProcedureName = "DD_SP_PoliciesMasterOrDetail";
                string SettingJson = GenericListCovertToJson<ApprovalAuthority>(approvalAuthority);
                SavePolicesInDb(new string[] { "@PoliciesId", "@Settings", "@DataEntryEditUserId" }, new string[] { ((int)enDAS_DD_PoliciesMasterTAB.ApprovalAuthority).ToString(), SettingJson, UserId }, storedProcedureName);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }            
        }
        public bool Metrics(Metrics metrics, string UserId)
        {
            try
            {
                string storedProcedureName = "DD_SP_PoliciesMasterOrDetail";
                string SettingJson = GenericListCovertToJson<Metrics>(metrics);
                SavePolicesInDb(new string[] { "@PoliciesId", "@Settings", "@DataEntryEditUserId" }, new string[] { ((int)enDAS_DD_PoliciesMasterTAB.Metrics).ToString(), SettingJson, UserId }, storedProcedureName);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public List<AnnualBudgetResponse> GetAnnualBudget(string year)
        {
            try
            {
                List<AnnualBudgetResponse> annualBudgetList = new List<AnnualBudgetResponse>();

                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    string _sp = "SELECT * FROM DAS_DD_AnnualBudget_Teams WHERE FiscalYear = @FiscalYear";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(_sp, con))
                    {
                        con.Open();
                        cmd.Parameters.AddWithValue("@FiscalYear", year);
                        cmd.ExecuteNonQuery();

                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                AnnualBudgetResponse budget = new AnnualBudgetResponse();
                                budget.Id = (int)reader["Id"];
                                budget.FiscalYear = reader["FiscalYear"].ToString();
                                budget.TeamId = reader["TeamId"].ToString();
                                budget.TeamName = reader["TeamName"].ToString();
                                budget.BudgetRps = (int)reader["BudgetRps"];
                                budget.CanBudgetExceed = (bool)reader["CanBudgetExceed"];
                                budget.LastSavedOn = (DateTime)reader["LastSavedOn"];
                                budget.LastSavedBy = reader["LastSavedBy"].ToString();
                                annualBudgetList.Add(budget);
                            }
                        }
                    }
                }
                return annualBudgetList;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool CreateAnnualBudget(AnnualBudgetRequest request)
        {
            try
            {
                DateTime localDate = DateTime.Now.ToLocalTime();
                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    string _sp = @"INSERT INTO DAS_DD_AnnualBudget_Teams (FiscalYear, TeamId, TeamName, BudgetRps, CanBudgetExceed, LastSavedBy, LastSavedOn) 
                            VALUES (@FiscalYear, @TeamId, @TeamName, @BudgetRps, @CanBudgetExceed, @LastSavedBy, @LastSavedOn);";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(_sp, con))
                    {
                        con.Open();
                        cmd.Parameters.AddWithValue("@FiscalYear", request.FiscalYear);
                        cmd.Parameters.AddWithValue("@TeamId", request.TeamId);
                        cmd.Parameters.AddWithValue("@TeamName", request.TeamName);
                        cmd.Parameters.AddWithValue("@BudgetRps", request.BudgetRps);
                        cmd.Parameters.AddWithValue("@CanBudgetExceed", request.CanBudgetExceed);
                        cmd.Parameters.AddWithValue("@LastSavedBy", request.LastSavedBy);
                        cmd.Parameters.AddWithValue("@LastSavedOn", localDate);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool UpdateAnnualBudget(AnnualBudgetResponse updateRequest)
        {
            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    string _sp = @"UPDATE DAS_DD_AnnualBudget_Teams 
                           SET TeamId = @TeamId,
                               TeamName = @TeamName,
                               BudgetRps = @BudgetRps,
                               CanBudgetExceed = @CanBudgetExceed,
                               LastSavedBy = @LastSavedBy,
                               LastSavedOn = @LastSavedOn 
                           WHERE Id = @Id";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(_sp, con))
                    {
                        cmd.Parameters.Clear();
                        con.Open();
                        cmd.Parameters.AddWithValue("@Id", updateRequest.Id);
                        cmd.Parameters.AddWithValue("@TeamId", updateRequest.TeamId);
                        cmd.Parameters.AddWithValue("@TeamName", updateRequest.TeamName);
                        cmd.Parameters.AddWithValue("@BudgetRps", updateRequest.BudgetRps);
                        cmd.Parameters.AddWithValue("@CanBudgetExceed", updateRequest.CanBudgetExceed);
                        cmd.Parameters.AddWithValue("@LastSavedBy", updateRequest.LastSavedBy);
                        cmd.Parameters.AddWithValue("@LastSavedOn", updateRequest.LastSavedOn);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                            return true;
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool DeleteAnnualBudget(int Id)
        {
            bool IsDeleted = false;
            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    string _sp = "DELETE FROM DAS_DD_AnnualBudget_Teams WHERE Id = @Id";
                    NpgsqlCommand cmd = new NpgsqlCommand(_sp, con);

                    con.Open();
                    cmd.Parameters.AddWithValue("@Id", Id);

                    cmd.ExecuteScalar();
                    return IsDeleted = true;
                }
            }
            catch (Exception ex)
            {
                return IsDeleted;
            }
        }

        public List<EmployeeDataResponse> GetEmployeeData() {
            try
            {
                List<EmployeeDataResponse> empData = new List<EmployeeDataResponse>();
                LoginComponent login = new LoginComponent(_configuration);
                var empDetails = login.GetRole();

                foreach (var empDetail in empDetails)
                {
                    EmployeeDataResponse emp = new EmployeeDataResponse();
                    emp.EmployeeId = empDetail.EmployeeId;
                    string name = string.IsNullOrEmpty(empDetail.EmployeeName) ? null : empDetail.EmployeeName;
                    string designation = string.IsNullOrEmpty(empDetail.EmployeeRole) ? null : empDetail.EmployeeRole;
                    emp.EmployeeName = name != null ? $"{name} ({designation})" : null;
                    empData.Add(emp);
                }
                return empData;
            }
            catch (Exception ex)
            {
                return null;
            }
        
        }

        public GetPolicy GetPoliciesbyId(int PolicyId)
        {
            string storedProcedureName = "DD_SP_GetPoliciesMasterOrDetail";
            GetPolicy policy = new GetPolicy();
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string query = "SELECT Settings, Name, DataEntryEditDateTime FROM " + storedProcedureName + "(:PolicyId)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("PolicyId", PolicyId);
                    con.Open();
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            policy.Settings = reader["Settings"] as string;
                            policy.EditBy = reader["Name"] as string;
                            policy.EditOn = (DateTime)(reader["DataEntryEditDateTime"] as DateTime?);
                        }
                    }
                }
            }
            return policy;
        }

        public string GetEmployeebyCode(string EmpCode)
        {
            string storedProcedureName = "DD_SP_GetEmployeeFromEMPCODE";
            DataTable dt = new DataTable();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string query = "SELECT * FROM " + storedProcedureName + "(:EmpCode)";
                using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, con))
                {
                    da.SelectCommand.CommandType = CommandType.Text;
                    da.SelectCommand.Parameters.AddWithValue("EmpCode", EmpCode);
                    con.Open();
                    da.Fill(dt);
                }
            }
            return DataTableToJSONWithStringBuilder(dt);
        }

        public string GetAllFiscalYear()
        {
            string storedProcedureName = "DD_SP_GetAllFiscalYears";
            DataTable dt = new DataTable();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string query = "SELECT * FROM " + storedProcedureName + "()";
                using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, con))
                {
                    da.SelectCommand.CommandType = CommandType.Text;
                    con.Open();
                    da.Fill(dt);
                }
            }
            return DataTableToJSONWithStringBuilder(dt);
        }

        private string GenericListCovertToJson<T>(T GenericList)
        {
            string Json = System.Text.Json.JsonSerializer.Serialize(GenericList, new JsonSerializerOptions { WriteIndented = true });
            return Json;
        }
        private void SavePolicesInDb(string[] nParameter, string[] nValues, string nSpName)
        {
            if (nParameter.Length != nValues.Length)
            {
                throw new ArgumentException("The number of parameters does not match the number of values.");
            }

            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    con.Open();

                    using (NpgsqlCommand cmd = new NpgsqlCommand($"CALL {nSpName}({string.Join(",", nParameter.Select(p => $":{p}"))})", con))
                    {
                        for (int i = 0; i < nParameter.Length; i++)
                        {
                            cmd.Parameters.AddWithValue($":{nParameter[i]}", nValues[i]);
                        }

                        int rowsAffected = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while saving policies to the database.", ex);
            }
        }

        public string DataTableToJSONWithStringBuilder(DataTable table)
        {
            var JSONString = new StringBuilder();
            if (table.Rows.Count > 0)
            {
                JSONString.Append("[");
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    JSONString.Append("{");
                    for (int j = 0; j < table.Columns.Count; j++)
                    {
                        if (j < table.Columns.Count - 1)
                        {
                            JSONString.Append("\"" + table.Columns[j].ColumnName.ToString() + "\":" + "\"" + table.Rows[i][j].ToString() + "\",");
                        }
                        else if (j == table.Columns.Count - 1)
                        {
                            JSONString.Append("\"" + table.Columns[j].ColumnName.ToString() + "\":" + "\"" + table.Rows[i][j].ToString() + "\"");
                        }
                    }
                    if (i == table.Rows.Count - 1)
                    {
                        JSONString.Append("}");
                    }
                    else
                    {
                        JSONString.Append("},");
                    }
                }
                JSONString.Append("]");
            }
            return JSONString.ToString();
        }


        public bool ProofOfReceiptPolicy(ProofOfReceiptPolicy proofOfReceiptPolicy, string ID)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("connectionString").ToString();
                string storedProcedureName = "DD_SP_PoliciesMasterOrDetail";
                string SettingJson = GenericListCovertToJson<ProofOfReceiptPolicy>(proofOfReceiptPolicy);

                SavePolicesInDb(new string[] { "PoliciesId", "Settings", "DataEntryEditUserId" },
                                new string[] { ((int)enDAS_DD_PoliciesMasterTAB.ProofOfReceptPolicy).ToString(), SettingJson, ID },
                                storedProcedureName);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool ConsentFormPolicy(ConsentFormPolicy consentFormPolicy, string ID)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("connectionString").ToString();
                string storedProcedureName = "DD_SP_PoliciesMasterOrDetail";
                string SettingJson = GenericListCovertToJson<ConsentFormPolicy>(consentFormPolicy);

                SavePolicesInDb(new string[] { "PoliciesId", "Settings", "DataEntryEditUserId" },
                                new string[] { ((int)enDAS_DD_PoliciesMasterTAB.ConsentFormPolicy).ToString(), SettingJson, ID },
                                storedProcedureName);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool UnderperformingDAS(UnderperformingDAS underperformingDAS, string ID)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("connectionString").ToString();
                string storedProcedureName = "DD_SP_PoliciesMasterOrDetail";
                string SettingJson = GenericListCovertToJson<UnderperformingDAS>(underperformingDAS);

                SavePolicesInDb(new string[] { "PoliciesId", "Settings", "DataEntryEditUserId" },
                                new string[] { ((int)enDAS_DD_PoliciesMasterTAB.UnderperformingDASResponsibility).ToString(), SettingJson, ID },
                                storedProcedureName);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool VendorQuotationPolicy(VendorQuotationPolicy vendorQuotation, string ID)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("connectionString").ToString();
                string storedProcedureName = "DD_SP_PoliciesMasterOrDetail";
                string SettingJson = GenericListCovertToJson<VendorQuotationPolicy>(vendorQuotation);

                SavePolicesInDb(new string[] { "PoliciesId", "Settings", "DataEntryEditUserId" }, new string[] { ((int)enDAS_DD_PoliciesMasterTAB.VendorQuotationPolicy).ToString(), SettingJson, ID }, storedProcedureName);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public bool ProjectCreationPolicy(ProjectCreationPolicy projectCreationPolicy, string ID)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("connectionString").ToString();
                string storedProcedureName = "DD_SP_PoliciesMasterOrDetail";
                string SettingJson = GenericListCovertToJson<ProjectCreationPolicy>(projectCreationPolicy);

                SavePolicesInDb(new string[] { "PoliciesId", "Settings", "DataEntryEditUserId" }, new string[] { ((int)enDAS_DD_PoliciesMasterTAB.ProjectCreationPolicy).ToString(), SettingJson, ID }, storedProcedureName);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool ChemistChangePolicy(DASChemistChangeAuthority chemistChnagePolicy, string ID)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("connectionString").ToString();
                string storedProcedureName = "DD_SP_PoliciesMasterOrDetail";
                string SettingJson = GenericListCovertToJson<DASChemistChangeAuthority>(chemistChnagePolicy);

                SavePolicesInDb(new string[] {"PoliciesId", "Settings", "DataEntryEditUserId" }, new string[] { ((int)enDAS_DD_PoliciesMasterTAB.ChemistChangePolicy).ToString(), SettingJson, ID }, storedProcedureName);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool EmailIntimationPolicy(EmailIntimationPolicy emailIntimationPolicy, string ID)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("connectionString").ToString();
                string storedProcedureName = "DD_SP_PoliciesMasterOrDetail";
                string SettingJson = GenericListCovertToJson<EmailIntimationPolicy>(emailIntimationPolicy);

                SavePolicesInDb(new string[] {"PoliciesId", "Settings", "DataEntryEditUserId" }, new string[] { ((int)enDAS_DD_PoliciesMasterTAB.EmailIntimationPolicy).ToString(), SettingJson, ID }, storedProcedureName);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<ApprovalAuthoritiesModel> GetApprovalAuthorities()
        {
            try
            {
                List<ApprovalAuthoritiesModel> response = new List<ApprovalAuthoritiesModel>();
                var data = new DashboardComponent(_configuration).GetEmployeeRoles();
                var roles = data.Where(x => x.RoleName != enRoles.SPO.ToString()).ToList();
                foreach (var role in roles)
                {
                    var model = new ApprovalAuthoritiesModel
                    {
                        Id = role.RoleName.Replace(" ", ""),
                        Text = role.RoleName,
                        PM = role.RoleName == "PM" ? Constants.PM_APPROVAL_AUTHORITY : string.Empty,
                        IsAllowedToApprove = false
                    };

                    response.Add(model);
                }
                return response;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


    }
    public class GetPolicy
    {
        public string Settings { get; set; }
        public string EditBy { get; set; }
        public DateTime EditOn { get; set; }
    }
    public class DasSuccessfullCriteria
    {
        public decimal DeviationPercentage { get; set; }
    }

    public class ProofOfReceiptPolicy
    {
        public decimal Amount { get; set; }
        public string ResponsiblePerson1 { get; set; }
        public string ResponsiblePerson2 { get; set; }
        public EmployeType Acknowledgment { get; set; }
    }
    public class EmployeType
    {
        public string EmployeeType1 { get; set; }
        public string EmployeeValue1 { get; set; }
        public string EmployeeType2 { get; set; }
        public string EmployeeValue2 { get; set; }
    }

    public class ConsentFormPolicy
    {
        public string Role { get; set; }
        public EmployeType Acknowledgment { get; set; }
        public string ChangeTitleOfAccountEmail { get; set; }
    }

    public class UnderperformingDAS
    {
        public string Role { get; set; }
        public int Date1 { get; set; }
        public int Date2 { get; set; }
    }

    public class VendorQuotationPolicy
    {
        public string BeneficiaryTypes { get; set; }
        public string Role { get; set; }
        public int MinimumNumberOfQuotation { get; set; }
        public int MinimumNumberOfQuotationInUploads { get; set; }
        public List<Employee> Employees { get; set; }

    }
    public class Employee
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
    }

    public class RejectedDas
    {
        public string Role { get; set; }
        public bool IsShow { get; set; }
        public bool IsShowTBD { get; set; }
    }
    public class EscalationPolicy
    {
        public decimal SM { get; set; }
        public decimal DSM { get; set; }
        public decimal PM { get; set; }
        public decimal BUH { get; set; }
    }

    public class ApprovalAuthority
    {
        public decimal HonorariumAmount { get; set; }
        public int SalesTarget { get; set; }
        public string UserRoles { get; set; }
        public string EmployeeValue { get; set; }
        public List<ApprovalAuthorityList> Role { get; set; }
    }
    public class Metrics
    {
        public int Teambudget { get; set; }
        public int ApprovalDays { get; set; }
    }
    public class ApprovalAuthorityList
    {
        public string Role { get; set; }
        public bool RoleVal { get; set; }
    }
   
    public class ProjectCreationPolicy
    {
        public string Role { get; set; }
    }

    public class DASChemistChangeAuthority
    {
        public string Role { get; set; }
        public string Intimation { get; set; }
        public bool IsCreateDAS { get; set; }
        public string Email { get; set; }
    }

    #region Annual Budget

    public class AnnualBudgetResponse
    {
        public int Id { get; set; }
        public string FiscalYear { get; set; }
        public string TeamId { get; set; }
        public string TeamName { get; set; }
        public int BudgetRps { get; set; }
        public bool CanBudgetExceed { get; set; }
        public string LastSavedBy { get; set; }
        public DateTime LastSavedOn { get; set; }
    }
    public class AnnualBudgetRequest
    {
        public string FiscalYear { get; set; }
        public string TeamId { get; set; }
        public string TeamName { get; set; }
        public int BudgetRps { get; set; }
        public bool CanBudgetExceed { get; set; } = false;
        public string LastSavedBy { get; set; }
        public DateTime LastSavedOn { get; set; }
    }

    public class EmailIntimationPolicy
    {
        public ProjectAndDas ProjectAndDAS { get; set; }
        public string UnderperformingReviews { get; set; }
        public ConsentAndProofOfReceipt ConsentFormAndPOR { get; set; }
        public DasVerification DASVerificationSummary { get; set; }
    }
    public class ProjectAndDas
    {
        public string Role { get; set; }
        public bool IsRequestRejected { get; set; }
        public bool IsClosed { get; set; }
        public List<Employee> Employees { get; set; }
    }
    public class ConsentAndProofOfReceipt
    {
        public int Days { get; set; }
        public string Roles { get; set; }
        public string DoctorRefused { get; set; }
        public string ConsentPORUploadIntimation { get; set; }
    }
    public class DasVerification
    {
        public string Role { get; set; }
        public string Email { get; set; }
        public string IntimationTime { get; set; }
    }

    public class EmployeeDataResponse {
            public string EmployeeId { get; set; }
            public string EmployeeName { get; set; }
            public string EmployeeRole { get; set; }
    }

    public class ApprovalAuthoritiesModel
    {
        public string Id { get; set; }         
        public string Text { get; set; }     
        public string PM { get; set; }  
        public bool IsAllowedToApprove { get; set; } 
    }



    #endregion
}
