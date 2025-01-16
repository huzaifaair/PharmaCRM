using System;
using System.Data;
using System.Text.RegularExpressions;
using Npgsql;
using CRM_V5_API.Models.Modules.Setup;
using Microsoft.AspNetCore.Mvc;

namespace CRM_V5_API.Models.Modules.Setup
{
    public class BrandGroupComponent
    {
        string result = "";

        private static bool IsHexadecimal(string input)
        {
            // Define a regular expression pattern for hexadecimal
            string pattern = @"^0x[0-9A-Fa-f]+$";

            // Use Regex.IsMatch to check if the input matches the pattern
            return Regex.IsMatch(input, pattern);
        }

        public static DataTable GetBrandGroup(string companyid, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("Sp_GetBrandGroup", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@companyid", companyid);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet DistributorsDataSet = new DataSet();
                        adapter.Fill(DistributorsDataSet);

                        return DistributorsDataSet.Tables.Count > 0 ? DistributorsDataSet.Tables[0] : null;
                    }
                }
            }
        }

        public static bool InsertBrandGroup(string Compcode, string ID, string Name, bool Active, string userid, string userEmpId, string UserEmpName, string UserEmpCode, string EntTerminal, string EntTerminalIP, string MaxBrandGroupId, string Operation, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            NpgsqlTransaction oTransaction = null;

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    oTransaction = connection.BeginTransaction();

                    using (var cmd = new NpgsqlCommand("Sp_BrandGroupDML", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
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
                        cmd.Parameters.AddWithValue("@MaxBrandGroupId", MaxBrandGroupId);
                        cmd.Parameters.AddWithValue("@Operation", Operation);

                        var messageParam = new NpgsqlParameter("@Message", NpgsqlTypes.NpgsqlDbType.Varchar, 1000)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(messageParam);

                        recordsAffected = cmd.ExecuteNonQuery();
                        Message = messageParam.Value.ToString().Trim();

                        if (Message.Contains("Successful") || Message.Contains("Validation"))
                        {
                            oTransaction.Commit();
                            return true;
                        }
                        else
                        {
                            oTransaction.Rollback();
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (oTransaction != null)
                    oTransaction.Rollback();
                return false;
            }
        }

        public static bool UpdateBrandGroup(string Compcode, string ID, string Name, bool Active, string userid, string userEmpId, string UserEmpName, string UserEmpCode, string EntTerminal, string EntTerminalIP, string MaxBrandGroupId, string Operation, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            NpgsqlTransaction oTransaction = null;

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    oTransaction = connection.BeginTransaction();

                    using (var cmd = new NpgsqlCommand("Sp_BrandGroupDML", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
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
                        cmd.Parameters.AddWithValue("@MaxBrandGroupId", MaxBrandGroupId);
                        cmd.Parameters.AddWithValue("@Operation", Operation);

                        var messageParam = new NpgsqlParameter("@Message", NpgsqlTypes.NpgsqlDbType.Varchar, 1000)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(messageParam);

                        recordsAffected = cmd.ExecuteNonQuery();
                        Message = messageParam.Value.ToString().Trim();

                        if (Message.Contains("Successful") || Message.Contains("Validation"))
                        {
                            oTransaction.Commit();
                            return true;
                        }
                        else
                        {
                            oTransaction.Rollback();
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (oTransaction != null)
                    oTransaction.Rollback();
                return false;
            }
        }

        public static bool DeleteBrandGroup(string Compcode, string ID, string Name, bool Active, string userid, string userEmpId, string UserEmpName, string UserEmpCode, string EntTerminal, string EntTerminalIP, string MaxBrandGroupId, string Operation, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            NpgsqlTransaction oTransaction = null;

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    oTransaction = connection.BeginTransaction();

                    using (var cmd = new NpgsqlCommand("Sp_BrandGroupDML", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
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
                        cmd.Parameters.AddWithValue("@MaxBrandGroupId", MaxBrandGroupId);
                        cmd.Parameters.AddWithValue("@Operation", Operation);

                        var messageParam = new NpgsqlParameter("@Message", NpgsqlTypes.NpgsqlDbType.Varchar, 1000)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(messageParam);

                        recordsAffected = cmd.ExecuteNonQuery();
                        Message = messageParam.Value.ToString().Trim();

                        if (Message.Contains("Successful") || Message.Contains("Validation"))
                        {
                            oTransaction.Commit();
                            return true;
                        }
                        else
                        {
                            oTransaction.Rollback();
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (oTransaction != null)
                    oTransaction.Rollback();
                return false;
            }
        }

        public class BrandGroupModel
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
