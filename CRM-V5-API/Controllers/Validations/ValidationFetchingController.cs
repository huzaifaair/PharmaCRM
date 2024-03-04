using System;
using System.Collections.Generic;
using System.Data;
using CRM_V5_API.Models;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SoftronicServices;
using System.Configuration;

namespace CRM_V5_API.Controllers
{
    [Produces("application/json")]
    [Route("api/ValidationFetching")]

    public class ValidationFetchingController : ControllerBase
    {
        private readonly DataServices dataservice;
        private readonly IConfiguration _configuration;
        
        public ValidationFetchingController(IConfiguration configuration)
        {
            _configuration = configuration;
            dataservice = new DataServices(_configuration);
            dataservice.BeginProcess(configuration.GetConnectionString("ConnectionString"));
        }

        [HttpGet("validationFetching")]
        public IActionResult ValidationFetching(string CompanyId, string Culture, string code, string formid)
        {
            try
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                Utilities Utilities = new Utilities(_configuration);
                DataSet ds = new DataSet();
                StringBuilder sbr = new StringBuilder();
                string result = string.Empty, Query = string.Empty;

                List<clsValidationFetching> list = new List<clsValidationFetching>();
                clsValidationFetching obj;

                sbr.Append("Exec sp_GetValidation");

                // Commented by babar
                // if (!string.IsNullOrEmpty(CompanyId))
                // {
                //     sbr.Append(" @CompanyId = " + CompanyId + ",");
                // }

                sbr.Append(" @CompanyId = " + Utilities.GetCompanyId(clientIP) + ",");

                if (!string.IsNullOrEmpty(Culture))
                {
                    sbr.Append(" @Culture = '" + Culture + "',");
                }
                if (!string.IsNullOrEmpty(code))
                {
                    sbr.Append(" @Code = '" + code + "'");
                }
                if (!string.IsNullOrEmpty(formid))
                {
                    sbr.Append(" @formid = '" + formid + "'");
                }
                if (Convert.ToString(sbr).Substring(sbr.Length - 1, 1) == ",")
                {
                    Query = Convert.ToString(sbr).Substring(0, sbr.Length - 1);
                }
                else
                {
                    Query = Convert.ToString(sbr);
                }
                result = dataservice.ExecuteReader(Query, ref ds);
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            obj = new clsValidationFetching();
                            if (dr["Code"] != DBNull.Value)
                                obj.Code = Convert.ToString(dr["Code"]);
                            if (dr["Description"] != DBNull.Value)
                                obj.Description = Convert.ToString(dr["Description"]);
                            list.Add(obj);
                        }
                }

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Some error occurred while fetching labels. Error Description: \"{ex.Message}\"");
            }
        }
    }
}
