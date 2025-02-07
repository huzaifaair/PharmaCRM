using Npgsql;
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

                string _sp = "CALL Sp_Workflow_Save(:Param_LoginCulture, :Param_LoginApplication, :Param_Module, :Param_LoginCompanyId, :Param_LoginEmpId, :Param_LoginUserId, :Param_EntTerminal, :Param_EntTerminalIP, :Param_FormId, :Param_WorkflowCode, :Param_ParentRecordId, :Param_RequestForEmpId, :ReturnVal)";
                using (var con = new NpgsqlConnection(connectionString))
                {
                    using (var cmd = new NpgsqlCommand(_sp, con))
                    {
                        cmd.CommandType = CommandType.Text;

                        cmd.Parameters.AddWithValue("Param_LoginCulture", Param_LoginCulture);
                        cmd.Parameters.AddWithValue("Param_LoginApplication", Param_LoginApplication);
                        cmd.Parameters.AddWithValue("Param_Module", Param_Module);
                        cmd.Parameters.AddWithValue("Param_LoginCompanyId", Param_LoginCompanyId);
                        cmd.Parameters.AddWithValue("Param_LoginEmpId", Param_LoginEmpId);
                        cmd.Parameters.AddWithValue("Param_LoginUserId", Param_LoginUserId);
                        cmd.Parameters.AddWithValue("Param_EntTerminal", Param_EntTerminal);
                        cmd.Parameters.AddWithValue("Param_EntTerminalIP", Param_EntTerminalIP);
                        cmd.Parameters.AddWithValue("Param_FormId", Param_FormId);
                        cmd.Parameters.AddWithValue("Param_WorkflowCode", Param_WorkflowCode);
                        cmd.Parameters.AddWithValue("Param_ParentRecordId", Param_ParentRecordId);
                        cmd.Parameters.AddWithValue("Param_RequestForEmpId", Param_RequestForEmpId);

                        var outputParam = new NpgsqlParameter("ReturnVal", NpgsqlTypes.NpgsqlDbType.Text)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);

                        await con.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();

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

                string _sp = "CALL Sp_Workflow_Save(:Param_LoginCulture, :Param_LoginApplication, :Param_Module, :Param_LoginCompanyId, :Param_LoginEmpId, :Param_LoginUserId, :Param_EntTerminal, :Param_EntTerminalIP, :Param_FormId, :Param_WorkflowCode, :Param_ParentRecordId, :Param_RequestForEmpId, :ReturnVal)";
                using (var con = new NpgsqlConnection(connectionString))
                {
                    using (var cmd = new NpgsqlCommand(_sp, con))
                    {
                        cmd.CommandType = CommandType.Text;

                        cmd.Parameters.AddWithValue("Param_LoginCulture", Param_LoginCulture);
                        cmd.Parameters.AddWithValue("Param_LoginApplication", Param_LoginApplication);
                        cmd.Parameters.AddWithValue("Param_Module", Param_Module);
                        cmd.Parameters.AddWithValue("Param_LoginCompanyId", Param_LoginCompanyId);
                        cmd.Parameters.AddWithValue("Param_LoginEmpId", Param_LoginEmpId);
                        cmd.Parameters.AddWithValue("Param_LoginUserId", Param_LoginUserId);
                        cmd.Parameters.AddWithValue("Param_EntTerminal", Param_EntTerminal);
                        cmd.Parameters.AddWithValue("Param_EntTerminalIP", Param_EntTerminalIP);
                        cmd.Parameters.AddWithValue("Param_FormId", Param_FormId);
                        cmd.Parameters.AddWithValue("Param_WorkflowCode", Param_WorkflowCode);
                        cmd.Parameters.AddWithValue("Param_ParentRecordId", Param_ParentRecordId);
                        cmd.Parameters.AddWithValue("Param_RequestForEmpId", Param_RequestForEmpId);

                        var outputParam = new NpgsqlParameter("ReturnVal", NpgsqlTypes.NpgsqlDbType.Text)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);

                        con.Open();
                        cmd.ExecuteNonQuery();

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
