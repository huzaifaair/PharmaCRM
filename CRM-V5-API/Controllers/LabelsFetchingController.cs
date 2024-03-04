using CRM_V5_API.Models.Modules.Personal;
using CRM_V5_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SoftronicServices;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CRM_V5_API.Controllers
{
    [Produces("application/json")]
    [Route("api/LabelsFetching")]

    public class LabelsFetchingController : ControllerBase
    {
        private readonly DataServices dataservice;
        private readonly IConfiguration _configuration;

        public LabelsFetchingController(IConfiguration configuration)
        {
            dataservice = new DataServices(configuration);
            _configuration = configuration;
            dataservice.BeginProcess(configuration.GetConnectionString("ConnectionString"));
        }

        [HttpGet("LabelsFetching")]
        public ActionResult<List<clsLabelsFetching>> LabelsFetching(string CompanyId, string Culture, string code, string formid)
        {
            try
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                Utilities Utilities = new Utilities(_configuration);
                DataSet ds = new DataSet();
                StringBuilder sbr = new StringBuilder();
                string result = string.Empty, Query = string.Empty;

                List<clsLabelsFetching> list = new List<clsLabelsFetching>();
                clsLabelsFetching obj;
                CompanyId = "-1";
                
                sbr.Append("Exec sp_GetLabelDescription");
                sbr.Append($" @CompanyId = {(string.IsNullOrEmpty(CompanyId) ? Utilities.GetCompanyId(clientIP) : CompanyId)},");
                sbr.Append($" @Culture = '{(string.IsNullOrEmpty(Culture) ? Utilities.GetAppCurrentUICulture(clientIP) : Culture)}'");

                if (!string.IsNullOrEmpty(code))
                {
                    sbr.Append($", @Code = '{code}'");
                }
                if (!string.IsNullOrEmpty(formid))
                {
                    sbr.Append($", @formid = '{formid}'");
                }
                //sbr.Append($" @Code = '{code}',");
                //sbr.Append($" @formid = '{formid}'");

                Query = Convert.ToString(sbr);
                result = dataservice.ExecuteReader(Query, ref ds);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj = new clsLabelsFetching();
                        obj.Code = Convert.ToString(dr["Code"]);
                        obj.Description = Convert.ToString(dr["Description"]);
                        list.Add(obj);
                    }
                }

                return list;
            }
            catch (Exception ex)
            {
                return BadRequest($"Some Error occured while fetching Labels, Error Description: {ex.Message}");
            }
        }

        [HttpGet("LabelsFetchingForFilters")]
        public ActionResult<List<clsLabelsFetchingForFilter>> LabelsFetchingForFilters(string CompanyId, string Culture, string code, string formid, string filter)
        {
            try
            {
                DataSet ds = new DataSet();
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                Utilities Utilities = new Utilities(_configuration);
                StringBuilder sbr = new StringBuilder();
                string result = string.Empty, Query = string.Empty;

                List<clsLabelsFetchingForFilter> list = new List<clsLabelsFetchingForFilter>();
                clsLabelsFetchingForFilter obj;

                sbr.Append("Exec sp_GetlabelDescriptionForFilters @IsFilter=1,");
                sbr.Append($" @CompanyId = {(string.IsNullOrEmpty(CompanyId) ? Utilities.GetCompanyId(clientIP) : CompanyId)},");
                sbr.Append($" @Culture = '{Culture}',");
                sbr.Append($" @Code = '{code}',");
                sbr.Append($" @formid = '{formid}',");
                sbr.Append($" @filter = '{filter}'");

                Query = Convert.ToString(sbr);
                result = dataservice.ExecuteReader(Query, ref ds);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj = new clsLabelsFetchingForFilter();
                        obj.Code = Convert.ToString(dr["Code"]);
                        obj.Description = Convert.ToString(dr["Description"]);
                        list.Add(obj);
                    }
                }

                return list;
            }
            catch (Exception ex)
            {
                return BadRequest($"Some Error occured while fetching Labels, Error Description: {ex.Message}");
            }
        }

        [HttpGet("LabelsFetchingGeneralSetups")]
        public ActionResult<List<GenSetups>> LabelsFetchingGeneralSetups(string smnid, string _companyid, string _culture)
        {
            try
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                Utilities Utilities = new Utilities(_configuration);
                if (string.IsNullOrEmpty(smnid) || smnid == "undefined")
                {
                    return BadRequest("Undefined Values");
                }

                if (string.IsNullOrEmpty(_companyid) || _companyid == "undefined")
                {
                    _companyid = Utilities.GetCompanyId(clientIP);
                }

                if (string.IsNullOrEmpty(_culture) || _culture == "undefined")
                {
                    _culture = Utilities.GetAppCurrentUICulture(clientIP);
                }

                DataSet ds = new DataSet();
                StringBuilder sbr = new StringBuilder();
                string result = string.Empty, Query = string.Empty;

                sbr.Append("Exec sp_GetDataofGeneralSetups");
                sbr.Append(" @sdlid = 0,");
                sbr.Append($" @smnid = {Convert.ToInt16(smnid)},");
                sbr.Append(" @smsid = 0,");
                sbr.Append($" @companyid = {_companyid},");
                sbr.Append(" @OperationName = 'GetWholeSetups',");
                sbr.Append($" @Culture = '{_culture}'");

                Query = Convert.ToString(sbr);
                result = dataservice.ExecuteReader(Query, ref ds);

                List<GenSetups> lstGenSetups = new List<GenSetups>();

                foreach (DataRow datarow in ds.Tables[0].Rows)
                {
                    GenSetups objGenSetups = new GenSetups();
                    objGenSetups.smsId = Convert.ToString(datarow["smsid"]);
                    objGenSetups.Code = Convert.ToString(datarow["Code"]);
                    objGenSetups.Name = Convert.ToString(datarow["Name"]);
                    objGenSetups.Flag = Convert.ToString(datarow["Color"]);
                    lstGenSetups.Add(objGenSetups);
                }

                return lstGenSetups;
            }
            catch (Exception ex)
            {
                return BadRequest($"Some Error occured while fetching Labels, Error Description: {ex.Message}");
            }
        }
    }
}
