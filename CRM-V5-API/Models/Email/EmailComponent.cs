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
        public async Task<bool> SendProjectCreationEmail(int CreatorEmpId, string CreatorUserId, int CompanyId, int ProjectId)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1001;
            int Param_ParentRecordId = ProjectId;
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

                    var response = returnVal;
                    if (response != null)
                    {
                        return true;
                    }
                }
            }
            return false;

        }
        public async Task<bool> SendProjectCreationEmailFellowApprover(int CreatorEmpId, string CreatorUserId, int CompanyId, int ProjectId)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1003;
            int Param_ParentRecordId = ProjectId;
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

                    var response = returnVal;
                    if (response != null)
                    {
                        return true;
                    }
                }
            }
            return false;

        }

        public async Task<bool> SendProjectApprovalEmailDSM(int CreatorEmpId, string CreatorUserId, int CompanyId, int ProjectId,int RequestForEmpId)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1006;
            int Param_ParentRecordId = ProjectId;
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
            return false;

        }

        public bool SendProjectRejectEmail(int CreatorEmpId, string CreatorUserId, int CompanyId, int ProjectId, int RequestForEmpId = 0)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1010;
            int Param_ParentRecordId = ProjectId;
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
            return false;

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

                    var response =  returnVal;
                    if (response != null) {
                        return true;
                    }
                }
            }
            return false;
        
        }
        public async Task<bool> SendDASCreationEmailFellowApprover(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASId)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1004;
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

                    var response = returnVal;
                    if (response != null)
                    {
                        return true;
                    }
                }
            }
            return false;

        }

        public async Task<bool> SendDASCreationEmailPMOrHigherAuthority(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASId)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1005;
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

                    var response = returnVal;
                    if (response != null)
                    {
                        return true;
                    }
                }
            }
            return false;

        }

        public bool SendDASRejectEmailHO(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASID, int RequestForEmpId = 0)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1008;
            int Param_ParentRecordId = DASID;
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
            return false;

        }
        public bool SendDASRejectEmailFF(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASID, int RequestForEmpId = 0)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1009;
            int Param_ParentRecordId = DASID;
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
            return false;

        }

        public bool SendDASApprovalByFinalAuthorityEmail(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASID, int RequestForEmpId = 0)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1011;
            int Param_ParentRecordId = DASID;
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
            return false;

        }

        public bool SendUploadConsentEmail(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASID, int RequestForEmpId = 0)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1018;
            int Param_ParentRecordId = DASID;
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
            return false;

        }

        public bool SendConsentUploadedEmail(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASID, int RequestForEmpId = 0)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1019;
            int Param_ParentRecordId = DASID;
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
            return false;

        }

        public bool SendConsentRefusalEmail(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASID, int RequestForEmpId = 0)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1021;
            int Param_ParentRecordId = DASID;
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
            return false;

        }

        public bool SendConsentDelegateEmail(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASID, int RequestForEmpId = 0)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1020;
            int Param_ParentRecordId = DASID;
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
            return false;

        }

        public bool SendQuotationUploadEmail(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASID, int RequestForEmpId = 0)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1016;
            int Param_ParentRecordId = DASID;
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
            return false;

        }

        public bool SendUploadedPOREmail(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASID, int RequestForEmpId = 0)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1023;
            int Param_ParentRecordId = DASID;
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
            return false;

        }
        public bool SendPORUploadedEmail(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASID, int RequestForEmpId = 0)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1024;
            int Param_ParentRecordId = DASID;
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
            return false;

        }

        public bool SendPORRefusalEmail(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASID, int RequestForEmpId = 0)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1025;
            int Param_ParentRecordId = DASID;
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
            return false;

        }
        public bool SendPORDelegateEmail(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASID, int RequestForEmpId = 0)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1026;
            int Param_ParentRecordId = DASID;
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
            return false;

        }

        public bool SendUnderperformingCommentEmail(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASID, int RequestForEmpId = 0)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1029;
            int Param_ParentRecordId = DASID;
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
            return false;

        }
        public bool SendUnderperformingEmail(int CreatorEmpId, string CreatorUserId, int CompanyId, int DASID, int RequestForEmpId = 0)
        {
            string Param_LoginCulture = "en-GB";
            string Param_LoginApplication = "PharmaCRMv2";
            string Param_Module = "DAS";
            int Param_LoginCompanyId = CompanyId;
            int Param_LoginEmpId = CreatorEmpId;
            string Param_LoginUserId = CreatorUserId;
            string Param_EntTerminal = "DESKTOP-89B0T5V";
            string Param_EntTerminalIP = "::1";
            string Param_FormId = "Dascreationandapproval";
            int Param_WorkflowCode = 1028;
            int Param_ParentRecordId = DASID;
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
            return false;

        }

    }
}
