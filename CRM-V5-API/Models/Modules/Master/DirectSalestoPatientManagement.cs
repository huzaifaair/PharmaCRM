using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using CRM_V5_API.DataAccess.CommonObjects;
using CRM_V5_API.Models.Modules.Setup;
using OfficeOpenXml;
using Softronic.ERP.DbCommon;
using OfficeOpenXml.Style;
using System.IO;
using System.Drawing;
using System.IO;
using System.Net.Mime;
using System.Net.Http.Headers;
using static StackExchange.Redis.Role;
using Microsoft.AspNetCore.Mvc;
using System.Data.Common;
using static CRM_V5_API.Models.General.GeneralComponent;
using Npgsql;


namespace CRM_V5_API.Models.Modules.Master
{
    public class DirectSalestoPatientManagement
    {

        public static DataTable GetTeams(string companyid, string selectedEmployee, int Type, int LoginEmpID, string LoginUserRole, string ConnectionString)
        {
            try
            {
                using (var connection = new NpgsqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (var cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeams_TargetForm", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@companyid", companyid);
                        cmd.Parameters.AddWithValue("@selectedEmployee", selectedEmployee);
                        cmd.Parameters.AddWithValue("@Type", Type);
                        cmd.Parameters.AddWithValue("@LoginEmpID", LoginEmpID);
                        cmd.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);

                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataSet TeamsDataSet = new DataSet();
                            adapter.Fill(TeamsDataSet);

                            return TeamsDataSet.Tables.Count > 0 ? TeamsDataSet.Tables[0] : null;
                        }
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                // Log or handle the exception
                Console.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }
    }

}

