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

        public async  Task<bool> SendDASCreationEmail(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASId) {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1002;
            int Param_ParentRecordId = DASId;
            int Param_RequestForEmpId = 292;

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

                    // Retrieve the return value
                    int returnCode = (int)cmd.Parameters[""].Value;

                    Console.WriteLine($"ReturnVal: {returnVal}, Return Value: {returnCode}");

                    var response =  returnVal;
                    if (response != null) {
                        return true;
                    }
                }
            }
            return false;
        
        }

    }
}
