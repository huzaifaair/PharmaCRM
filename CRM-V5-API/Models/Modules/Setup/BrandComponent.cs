using System;
using System.Data;
using System.Text.RegularExpressions;
using Npgsql;
using CRM_V5_API.Models.Modules.Setup;
using Microsoft.AspNetCore.Mvc;
using static CRM_V5_API.Controllers.Security.SecurityController;

namespace CRM_V5_API.Models.Modules.Setup
{
    public class BrandComponent
    {
        string result = "";

        private static bool IsHexadecimal(string input)
        {
            // Define a regular expression pattern for hexadecimal
            string pattern = @"^0x[0-9A-Fa-f]+$";

            // Use Regex.IsMatch to check if the input matches the pattern
            return Regex.IsMatch(input, pattern);
        }

        public static DataTable GetBrand(string companyid, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                DataTable dt = new DataTable();
                string query = "SELECT * FROM Sp_GetBrand(@companyid)"; // Modify with actual stored procedure call

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }

                return dt.Rows.Count > 0 ? dt : null;
            }
        }

        public static bool InsertBrand(string Compcode, string ID, string Name, bool Active, string userid, string userEmpId, string UserEmpName, string UserEmpCode, string EntTerminal, string EntTerminalIP, string MaxBrandId, string Operation, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            NpgsqlTransaction transaction = null;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_BrandDML", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        transaction = connection.BeginTransaction();
                        cmd.Transaction = transaction;

                        // Add parameters to the command
                        cmd.Parameters.AddWithValue("@companyid", Compcode);
                        cmd.Parameters.AddWithValue("@Id", ID);
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@Active", Active);
                        cmd.Parameters.AddWithValue("@userid", userid);
                        cmd.Parameters.AddWithValue("@userEmpId", userEmpId);
                        cmd.Parameters.AddWithValue("@UserEmpName", UserEmpName);
                        cmd.Parameters.AddWithValue("@UserEmpCode", UserEmpCode);
                        cmd.Parameters.AddWithValue("@EntTerminal", EntTerminal);
                        cmd.Parameters.AddWithValue("@EntTerminalIP", EntTerminalIP);
                        cmd.Parameters.AddWithValue("@MaxBrandId", MaxBrandId);
                        cmd.Parameters.AddWithValue("@Operation", Operation);

                        // Output parameter
                        NpgsqlParameter messageParam = new NpgsqlParameter("@Message", NpgsqlTypes.NpgsqlDbType.Text)
                        {
                            Direction = ParameterDirection.Output,
                            Size = 1000
                        };
                        cmd.Parameters.Add(messageParam);

                        // Execute the command
                        recordsAffected = cmd.ExecuteNonQuery();
                        Message = messageParam.Value.ToString().Trim();

                        if (Message.Contains("Successful") || Message.Contains("Validation"))
                        {
                            transaction.Commit();
                            return true;
                        }
                        else
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }
                }
            }
            catch (Exception)
            {
                if (transaction != null)
                    transaction.Rollback();
                return false;
            }
        }

        public static bool UpdateBrand(string Compcode, string ID, string Name, bool Active, string userid, string userEmpId, string UserEmpName, string UserEmpCode, string EntTerminal, string EntTerminalIP, string MaxBrandId, string Operation, string Connectionstring, out string Message)
        {
            return InsertBrand(Compcode, ID, Name, Active, userid, userEmpId, UserEmpName, UserEmpCode, EntTerminal, EntTerminalIP, MaxBrandId, Operation, Connectionstring, out Message);
        }

        public static bool DeleteBrand(string Compcode, string ID, string Name, bool Active, string userid, string userEmpId, string UserEmpName, string UserEmpCode, string EntTerminal, string EntTerminalIP, string MaxBrandId, string Operation, string Connectionstring, out string Message)
        {
            return InsertBrand(Compcode, ID, Name, Active, userid, userEmpId, UserEmpName, UserEmpCode, EntTerminal, EntTerminalIP, MaxBrandId, Operation, Connectionstring, out Message);
        }

        public class BrandModel
        {
            public string? Compcode { get; set; }
            public string? id { get; set; }
            public string? Name { get; set; }
            public bool? Active { get; set; }
            public string? EntUser { get; set; }
            public string? EntUserCode { get; set; }
            public string? EntUserEmpID { get; set; }
            public string? EntUserEmpName { get; set; }
            public string? EntTerm { get; set; }
            public string? EntTermIP { get; set; }
            public string? EntDate { get; set; }
            public string? Maxid { get; set; }
        }
    }
}
