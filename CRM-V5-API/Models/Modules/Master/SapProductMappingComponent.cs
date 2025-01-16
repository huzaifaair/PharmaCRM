using System;
using System.Data;
using Npgsql;
using CRM_V5_API.Models.Modules.Setup;
using Microsoft.AspNetCore.Mvc;

namespace CRM_V5_API.Models.Modules.Master
{
    public class SapProductMappingComponent
    {
        string result = "";

        // Migrated GetSapProduct to use Npgsql (PostgreSQL)
        public static DataTable GetSapProduct(string companyid, string ConnectionString)
        {
            // Npgsql connection object for PostgreSQL
            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
            {
                // Open the connection
                conn.Open();

                // Create the command object and set the procedure name
                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_GetSAPProducts", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add parameters to the command
                    cmd.Parameters.AddWithValue("@Compcode", companyid);

                    // Create a data adapter to fill the data
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        // Create a DataSet to hold the result
                        DataSet AllowancesDataSet = new DataSet();
                        da.Fill(AllowancesDataSet);

                        // Check if there are any tables in the dataset and return the first one
                        if (AllowancesDataSet.Tables.Count > 0)
                        {
                            return AllowancesDataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }
    }

    public class SAPProductModel
    {
        public int? SAPProductID { get; set; }
        public string? SAPProductName { get; set; }
    }
}
