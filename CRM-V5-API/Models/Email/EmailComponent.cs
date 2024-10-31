using SoftronicServices;
using System.Data;
using System.Data.SqlClient;

namespace CRM_V5_API.Models.Email
{
    public class EmailComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        private readonly string connectionString;

        public EmailComponent(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }

        public async Task<bool> SendEmailAsync(int CreatorEmpId, string CreatorUserId, int CompanyId, int RecordId, string FormId, int WorkflowCode, int RequestForEmpId = 0)
        {
            try
            {



                string Param_LoginCulture = Constants.Param_LoginCulture;
                string Param_LoginApplication = Constants.Param_LoginApplication;
                string Param_Module = Constants.Param_Module;
                int Param_LoginCompanyId = CompanyId;
                int Param_LoginEmpId = CreatorEmpId;
                string Param_LoginUserId = CreatorUserId;
                string Param_EntTerminal = "_";
                string Param_EntTerminalIP = "_";
                string Param_FormId = FormId;
                int Param_WorkflowCode = WorkflowCode;
                int Param_ParentRecordId = RecordId;
                int Param_RequestForEmpId = RequestForEmpId;

                string _sp = "Sp_Workflow_Save";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("Sp_Workflow_Save", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Input parameters
                        cmd.Parameters.AddWithValue("@Param_LoginCulture", Param_LoginCulture);
                        cmd.Parameters.AddWithValue("@Param_LoginApplication", Param_LoginApplication);
                        cmd.Parameters.AddWithValue("@Param_Module", Param_Module);
                        cmd.Parameters.AddWithValue("@Param_LoginCompanyId", Param_LoginCompanyId);
                        cmd.Parameters.AddWithValue("@Param_LoginEmpId", Param_LoginEmpId);
                        cmd.Parameters.AddWithValue("@Param_LoginUserId", Param_LoginUserId);
                        cmd.Parameters.AddWithValue("@Param_EntTerminal", Param_EntTerminal);
                        cmd.Parameters.AddWithValue("@Param_EntTerminalIP", Param_EntTerminalIP);
                        cmd.Parameters.AddWithValue("@Param_FormId", Param_FormId);
                        cmd.Parameters.AddWithValue("@Param_WorkflowCode", Param_WorkflowCode);
                        cmd.Parameters.AddWithValue("@Param_ParentRecordId", Param_ParentRecordId);
                        cmd.Parameters.AddWithValue("@Param_RequestForEmpId", Param_RequestForEmpId);

                        // Output parameter
                        SqlParameter outputParam = new SqlParameter("@ReturnVal", SqlDbType.NVarChar, -1)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);

                        // Return value
                        SqlParameter returnValue = new SqlParameter
                        {
                            Direction = ParameterDirection.ReturnValue
                        };
                        cmd.Parameters.Add(returnValue);
                        await con.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();

                        // Retrieve the output value
                        string returnVal = outputParam.Value.ToString();

                        var response = returnVal;
                        if (response != null)
                        {
                            return true;
                        }
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;

            }
        }
        public bool SendEmail(int CreatorEmpId, string CreatorUserId, int CompanyId, int RecordId, string FormId, int WorkflowCode, int RequestForEmpId = 0)
        {
            try
            {


                string Param_LoginCulture = Constants.Param_LoginCulture;
                string Param_LoginApplication = Constants.Param_LoginApplication;
                string Param_Module = Constants.Param_Module;
                int Param_LoginCompanyId = CompanyId;
                int Param_LoginEmpId = CreatorEmpId;
                string Param_LoginUserId = CreatorUserId;
                string Param_EntTerminal = "_";
                string Param_EntTerminalIP = "_";
                string Param_FormId = FormId;
                int Param_WorkflowCode = WorkflowCode;
                int Param_ParentRecordId = RecordId;
                int Param_RequestForEmpId = RequestForEmpId;
                string _sp = "Sp_Workflow_Save";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("Sp_Workflow_Save", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Input parameters
                        cmd.Parameters.AddWithValue("@Param_LoginCulture", Param_LoginCulture);
                        cmd.Parameters.AddWithValue("@Param_LoginApplication", Param_LoginApplication);
                        cmd.Parameters.AddWithValue("@Param_Module", Param_Module);
                        cmd.Parameters.AddWithValue("@Param_LoginCompanyId", Param_LoginCompanyId);
                        cmd.Parameters.AddWithValue("@Param_LoginEmpId", Param_LoginEmpId);
                        cmd.Parameters.AddWithValue("@Param_LoginUserId", Param_LoginUserId);
                        cmd.Parameters.AddWithValue("@Param_EntTerminal", Param_EntTerminal);
                        cmd.Parameters.AddWithValue("@Param_EntTerminalIP", Param_EntTerminalIP);
                        cmd.Parameters.AddWithValue("@Param_FormId", Param_FormId);
                        cmd.Parameters.AddWithValue("@Param_WorkflowCode", Param_WorkflowCode);
                        cmd.Parameters.AddWithValue("@Param_ParentRecordId", Param_ParentRecordId);
                        cmd.Parameters.AddWithValue("@Param_RequestForEmpId", Param_RequestForEmpId);

                        // Output parameter
                        SqlParameter outputParam = new SqlParameter("@ReturnVal", SqlDbType.NVarChar, -1)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);

                        // Return value
                        SqlParameter returnValue = new SqlParameter
                        {
                            Direction = ParameterDirection.ReturnValue
                        };
                        cmd.Parameters.Add(returnValue);
                        con.Open();
                        cmd.ExecuteNonQuery();

                        // Retrieve the output value
                        string returnVal = outputParam.Value.ToString();

                        var response = returnVal;
                        if (response != null)
                        {
                            return true;
                        }
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
      
    }
}
